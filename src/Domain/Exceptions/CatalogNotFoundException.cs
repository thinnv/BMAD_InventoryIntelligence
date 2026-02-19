namespace InventoryIntelligence.Domain.Exceptions;

public class CatalogNotFoundException : Exception
{
    public CatalogNotFoundException(int catalogId)
        : base($"Catalog with ID {catalogId} was not found.")
    {
        CatalogId = catalogId;
    }

    public int CatalogId { get; }
}
