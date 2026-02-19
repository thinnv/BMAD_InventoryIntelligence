using InventoryIntelligence.Application.Common.Interfaces;
using InventoryIntelligence.Application.Common.Models;
using InventoryIntelligence.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace InventoryIntelligence.Infrastructure.Services;

/// <summary>
/// ONNX-based object detection service using YOLOv8.
/// </summary>
public class OnnxObjectDetectionService : IObjectDetectionService, IDisposable
{
    private readonly ILogger<OnnxObjectDetectionService> _logger;
    private readonly OnnxOptions _options;
    private readonly InferenceSession _session;
    private readonly string[] _classLabels;
    private bool _disposed;

    public OnnxObjectDetectionService(
        IOptions<OnnxOptions> options,
        ILogger<OnnxObjectDetectionService> logger)
    {
        _options = options.Value;
        _logger = logger;

        var modelPath = Path.Combine(AppContext.BaseDirectory, _options.ModelPath);
        
        if (!File.Exists(modelPath))
        {
            _logger.LogWarning("ONNX model not found at {ModelPath}. Detection will fail until model is provided.", modelPath);
            // Create a placeholder session options - will fail on actual detection
            _session = null!;
            _classLabels = Array.Empty<string>();
            return;
        }

        var sessionOptions = new SessionOptions();
        
        if (_options.UseGpu)
        {
            try
            {
                // Try to add CUDA or DirectML provider
                sessionOptions.AppendExecutionProvider_CPU(); // Fallback
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "GPU acceleration not available, falling back to CPU");
            }
        }

        _session = new InferenceSession(modelPath, sessionOptions);
        _classLabels = GetCocoClassLabels();
        
        _logger.LogInformation("ONNX model loaded from {ModelPath}", modelPath);
    }

    public string ModelVersion => "yolov8n-v1.0";

    public IReadOnlyList<string> ClassLabels => _classLabels;

    public async Task<IReadOnlyList<DetectionResultDto>> DetectAsync(
        byte[] imageBytes,
        float confidenceThreshold = 0.5f,
        CancellationToken cancellationToken = default)
    {
        if (_session == null)
        {
            throw new InferenceFailedException("ONNX model not loaded. Ensure the model file exists.");
        }

        try
        {
            return await Task.Run(() => RunInference(imageBytes, confidenceThreshold), cancellationToken);
        }
        catch (Exception ex) when (ex is not InferenceFailedException and not InvalidImageException)
        {
            _logger.LogError(ex, "Inference failed");
            throw new InferenceFailedException("Object detection failed", ex);
        }
    }

    private IReadOnlyList<DetectionResultDto> RunInference(byte[] imageBytes, float confidenceThreshold)
    {
        using var image = LoadAndPreprocessImage(imageBytes);
        var inputTensor = ImageToTensor(image);

        var inputName = _session.InputMetadata.Keys.First();
        var inputs = new List<NamedOnnxValue>
        {
            NamedOnnxValue.CreateFromTensor(inputName, inputTensor)
        };

        using var results = _session.Run(inputs);
        var output = results.First().AsTensor<float>();

        return ParseYoloOutput(output, confidenceThreshold, image.Width, image.Height);
    }

    private Image<Rgb24> LoadAndPreprocessImage(byte[] imageBytes)
    {
        try
        {
            var image = Image.Load<Rgb24>(imageBytes);
            image.Mutate(x => x.Resize(_options.InputWidth, _options.InputHeight));
            return image;
        }
        catch (Exception ex)
        {
            throw new InvalidImageException("Failed to load or process image", ex);
        }
    }

    private DenseTensor<float> ImageToTensor(Image<Rgb24> image)
    {
        var tensor = new DenseTensor<float>(new[] { 1, 3, _options.InputHeight, _options.InputWidth });

        image.ProcessPixelRows(accessor =>
        {
            for (int y = 0; y < accessor.Height; y++)
            {
                var row = accessor.GetRowSpan(y);
                for (int x = 0; x < row.Length; x++)
                {
                    var pixel = row[x];
                    // Normalize to 0-1 range
                    tensor[0, 0, y, x] = pixel.R / 255f; // Red channel
                    tensor[0, 1, y, x] = pixel.G / 255f; // Green channel
                    tensor[0, 2, y, x] = pixel.B / 255f; // Blue channel
                }
            }
        });

        return tensor;
    }

    private List<DetectionResultDto> ParseYoloOutput(Tensor<float> output, float confidenceThreshold, int originalWidth, int originalHeight)
    {
        var results = new List<DetectionResultDto>();
        
        // YOLOv8 output format: [1, 84, 8400] where 84 = 4 (bbox) + 80 (classes)
        // Transposed to [1, 8400, 84] for easier processing
        var dimensions = output.Dimensions.ToArray();
        
        if (dimensions.Length < 2)
        {
            return results;
        }

        var numDetections = dimensions[2]; // 8400 potential detections
        var numClasses = dimensions[1] - 4; // 80 classes (84 - 4 bbox coords)

        for (int i = 0; i < numDetections; i++)
        {
            // Find best class
            float maxScore = 0;
            int maxClassIndex = 0;

            for (int c = 0; c < numClasses; c++)
            {
                var score = output[0, c + 4, i];
                if (score > maxScore)
                {
                    maxScore = score;
                    maxClassIndex = c;
                }
            }

            if (maxScore < confidenceThreshold)
            {
                continue;
            }

            // Extract bounding box (center x, center y, width, height)
            var cx = output[0, 0, i];
            var cy = output[0, 1, i];
            var w = output[0, 2, i];
            var h = output[0, 3, i];

            // Convert to top-left corner format and scale to original image size
            var scaleX = originalWidth / (float)_options.InputWidth;
            var scaleY = originalHeight / (float)_options.InputHeight;

            results.Add(new DetectionResultDto
            {
                Label = maxClassIndex < _classLabels.Length ? _classLabels[maxClassIndex] : $"class_{maxClassIndex}",
                Confidence = maxScore,
                X = (cx - w / 2) * scaleX,
                Y = (cy - h / 2) * scaleY,
                Width = w * scaleX,
                Height = h * scaleY
            });
        }

        // Apply Non-Maximum Suppression (NMS)
        return ApplyNms(results, 0.45f);
    }

    private static List<DetectionResultDto> ApplyNms(List<DetectionResultDto> detections, float iouThreshold)
    {
        var result = new List<DetectionResultDto>();
        var sorted = detections.OrderByDescending(d => d.Confidence).ToList();

        while (sorted.Count > 0)
        {
            var best = sorted[0];
            result.Add(best);
            sorted.RemoveAt(0);

            sorted = sorted.Where(d => CalculateIou(best, d) < iouThreshold).ToList();
        }

        return result;
    }

    private static float CalculateIou(DetectionResultDto a, DetectionResultDto b)
    {
        var x1 = Math.Max(a.X, b.X);
        var y1 = Math.Max(a.Y, b.Y);
        var x2 = Math.Min(a.X + a.Width, b.X + b.Width);
        var y2 = Math.Min(a.Y + a.Height, b.Y + b.Height);

        var intersection = Math.Max(0, x2 - x1) * Math.Max(0, y2 - y1);
        var areaA = a.Width * a.Height;
        var areaB = b.Width * b.Height;
        var union = areaA + areaB - intersection;

        return union > 0 ? intersection / union : 0;
    }

    private static string[] GetCocoClassLabels()
    {
        return new[]
        {
            "person", "bicycle", "car", "motorcycle", "airplane", "bus", "train", "truck", "boat",
            "traffic light", "fire hydrant", "stop sign", "parking meter", "bench", "bird", "cat",
            "dog", "horse", "sheep", "cow", "elephant", "bear", "zebra", "giraffe", "backpack",
            "umbrella", "handbag", "tie", "suitcase", "frisbee", "skis", "snowboard", "sports ball",
            "kite", "baseball bat", "baseball glove", "skateboard", "surfboard", "tennis racket",
            "bottle", "wine glass", "cup", "fork", "knife", "spoon", "bowl", "banana", "apple",
            "sandwich", "orange", "broccoli", "carrot", "hot dog", "pizza", "donut", "cake",
            "chair", "couch", "potted plant", "bed", "dining table", "toilet", "tv", "laptop",
            "mouse", "remote", "keyboard", "cell phone", "microwave", "oven", "toaster", "sink",
            "refrigerator", "book", "clock", "vase", "scissors", "teddy bear", "hair drier", "toothbrush"
        };
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _session?.Dispose();
            _disposed = true;
        }
    }
}
