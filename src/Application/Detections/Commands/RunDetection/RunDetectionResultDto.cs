namespace InventoryIntelligence.Application.Detections.Commands.RunDetection;

public class RunDetectionResultDto
{
    public int DetectionRequestId { get; init; }
    public required string ModelVersion { get; init; }
    public int TotalDetections { get; init; }
    public IReadOnlyList<DetectionItemDto> Detections { get; init; } = [];
    public TimeSpan ProcessingTime { get; init; }
}

public class DetectionItemDto
{
    public required string Label { get; init; }
    public float Confidence { get; init; }
    public BoundingBoxDto BoundingBox { get; init; } = null!;
    public MatchedProductDto? MatchedProduct { get; init; }
}

public class BoundingBoxDto
{
    public float X { get; init; }
    public float Y { get; init; }
    public float Width { get; init; }
    public float Height { get; init; }
}

public class MatchedProductDto
{
    public int Id { get; init; }
    public required string Sku { get; init; }
    public required string Name { get; init; }
}
