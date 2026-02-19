namespace InventoryIntelligence.Application.Common.Models;

/// <summary>
/// Represents a single detection result from ONNX model inference.
/// </summary>
public class DetectionResultDto
{
    /// <summary>
    /// The detected object label (class name from YOLO).
    /// </summary>
    public required string Label { get; init; }

    /// <summary>
    /// Confidence score between 0.0 and 1.0.
    /// </summary>
    public float Confidence { get; init; }

    /// <summary>
    /// Bounding box X coordinate (top-left corner).
    /// </summary>
    public float X { get; init; }

    /// <summary>
    /// Bounding box Y coordinate (top-left corner).
    /// </summary>
    public float Y { get; init; }

    /// <summary>
    /// Bounding box width.
    /// </summary>
    public float Width { get; init; }

    /// <summary>
    /// Bounding box height.
    /// </summary>
    public float Height { get; init; }
}
