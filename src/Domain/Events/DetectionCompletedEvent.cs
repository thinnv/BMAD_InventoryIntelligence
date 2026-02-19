namespace InventoryIntelligence.Domain.Events;

public class DetectionCompletedEvent : BaseEvent
{
    public DetectionCompletedEvent(Entities.DetectionRequest detectionRequest)
    {
        DetectionRequest = detectionRequest;
    }

    public Entities.DetectionRequest DetectionRequest { get; }
}
