namespace InventoryIntelligence.Domain.Events;

public class CatalogCreatedEvent : BaseEvent
{
    public CatalogCreatedEvent(Entities.Catalog catalog)
    {
        Catalog = catalog;
    }

    public Entities.Catalog Catalog { get; }
}
