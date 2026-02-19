using InventoryIntelligence.Domain.Events;
using InventoryIntelligence.Domain.ValueObjects;

namespace InventoryIntelligence.Domain.Entities;

public class DetectionRequest : BaseAuditableEntity
{
    public int CatalogId { get; set; }

    public DetectionStatus Status { get; set; }

    public string ModelVersionValue { get; private set; } = null!;

    public ModelVersion ModelVersion
    {
        get => ModelVersion.From(ModelVersionValue);
        set => ModelVersionValue = value.Value;
    }

    public string? ErrorMessage { get; set; }

    public DateTimeOffset? CompletedAt { get; set; }

    public Catalog Catalog { get; set; } = null!;

    private readonly List<DetectionResult> _results = new();
    public IReadOnlyCollection<DetectionResult> Results => _results.AsReadOnly();

    public static DetectionRequest Create(int catalogId, ModelVersion modelVersion)
    {
        return new DetectionRequest
        {
            CatalogId = catalogId,
            Status = DetectionStatus.Pending,
            ModelVersionValue = modelVersion.Value
        };
    }

    public void MarkProcessing()
    {
        Status = DetectionStatus.Processing;
    }

    public void MarkCompleted(IEnumerable<DetectionResult> results)
    {
        foreach (var result in results)
        {
            _results.Add(result);
        }

        Status = DetectionStatus.Completed;
        CompletedAt = DateTimeOffset.UtcNow;

        AddDomainEvent(new DetectionCompletedEvent(this));
    }

    public void MarkFailed(string errorMessage)
    {
        Status = DetectionStatus.Failed;
        ErrorMessage = errorMessage;
        CompletedAt = DateTimeOffset.UtcNow;
    }
}
