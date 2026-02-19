namespace InventoryIntelligence.Application.Detections.Queries.GetDetectionHistory;

public class DetectionHistoryDto
{
    public int Id { get; init; }
    public int CatalogId { get; init; }
    public required string CatalogName { get; init; }
    public required string Status { get; init; }
    public required string ModelVersion { get; init; }
    public int ResultCount { get; init; }
    public string? ErrorMessage { get; init; }
    public DateTimeOffset Created { get; init; }
}
