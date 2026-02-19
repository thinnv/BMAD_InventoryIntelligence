using InventoryIntelligence.Application.Common.Models;

namespace InventoryIntelligence.Application.Common.Interfaces;

/// <summary>
/// Interface for ONNX-based object detection service.
/// </summary>
public interface IObjectDetectionService
{
    /// <summary>
    /// Runs object detection on the provided image bytes.
    /// </summary>
    /// <param name="imageBytes">The raw image bytes (JPEG, PNG, etc.).</param>
    /// <param name="confidenceThreshold">Minimum confidence threshold for detections (0.0-1.0).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A list of detection results.</returns>
    Task<IReadOnlyList<DetectionResultDto>> DetectAsync(
        byte[] imageBytes,
        float confidenceThreshold = 0.5f,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the current model version.
    /// </summary>
    string ModelVersion { get; }

    /// <summary>
    /// Gets the list of class labels the model can detect.
    /// </summary>
    IReadOnlyList<string> ClassLabels { get; }
}
