namespace InventoryIntelligence.Application.Catalogs.Queries.GetCatalogs;

public class CatalogBriefDto
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
    public bool IsActive { get; init; }
    public int ProductCount { get; init; }
    public DateTimeOffset Created { get; init; }
}
