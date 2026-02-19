using InventoryIntelligence.Domain.ValueObjects;

namespace InventoryIntelligence.Domain.Entities;

public class DetectionResult : BaseEntity
{
    public int DetectionRequestId { get; set; }

    public int? ProductId { get; set; }

    public string DetectedLabel { get; set; } = null!;

    // Value object backing fields for EF Core
    public float ConfidenceValue { get; private set; }
    public float BoundingBoxX { get; private set; }
    public float BoundingBoxY { get; private set; }
    public float BoundingBoxWidth { get; private set; }
    public float BoundingBoxHeight { get; private set; }

    public Confidence Confidence
    {
        get => Confidence.From(ConfidenceValue);
        set => ConfidenceValue = value.Value;
    }

    public BoundingBox BoundingBox
    {
        get => BoundingBox.Create(BoundingBoxX, BoundingBoxY, BoundingBoxWidth, BoundingBoxHeight);
        set
        {
            BoundingBoxX = value.X;
            BoundingBoxY = value.Y;
            BoundingBoxWidth = value.Width;
            BoundingBoxHeight = value.Height;
        }
    }

    public DetectionRequest DetectionRequest { get; set; } = null!;

    public Product? Product { get; set; }

    public static DetectionResult Create(
        int detectionRequestId,
        string detectedLabel,
        Confidence confidence,
        BoundingBox boundingBox,
        int? productId = null)
    {
        return new DetectionResult
        {
            DetectionRequestId = detectionRequestId,
            DetectedLabel = detectedLabel,
            ConfidenceValue = confidence.Value,
            BoundingBoxX = boundingBox.X,
            BoundingBoxY = boundingBox.Y,
            BoundingBoxWidth = boundingBox.Width,
            BoundingBoxHeight = boundingBox.Height,
            ProductId = productId
        };
    }
}
