namespace InventoryIntelligence.Infrastructure.Services;

/// <summary>
/// Configuration options for the ONNX object detection service.
/// </summary>
public class OnnxOptions
{
    public const string SectionName = "Onnx";

    /// <summary>
    /// Path to the ONNX model file.
    /// </summary>
    public string ModelPath { get; set; } = "Models/yolov8n.onnx";

    /// <summary>
    /// Default confidence threshold for detections.
    /// </summary>
    public float DefaultConfidenceThreshold { get; set; } = 0.5f;

    /// <summary>
    /// Input image width expected by the model.
    /// </summary>
    public int InputWidth { get; set; } = 640;

    /// <summary>
    /// Input image height expected by the model.
    /// </summary>
    public int InputHeight { get; set; } = 640;

    /// <summary>
    /// Enable GPU acceleration (requires CUDA/DirectML).
    /// </summary>
    public bool UseGpu { get; set; } = false;
}
