namespace InventoryIntelligence.Application.Catalogs.Queries.GetCatalogById;

public class CatalogDto
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
    public bool IsActive { get; init; }
    public IReadOnlyList<ProductBriefDto> Products { get; init; } = [];
    public DateTimeOffset Created { get; init; }
    public DateTimeOffset LastModified { get; init; }
}

public class ProductBriefDto
{
    public int Id { get; init; }
    public required string Sku { get; init; }
    public required string Name { get; init; }
    public string? Category { get; init; }
}
