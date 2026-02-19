namespace InventoryIntelligence.Application.Products.Queries.GetProducts;

public class ProductDto
{
    public int Id { get; init; }
    public int CatalogId { get; init; }
    public required string CatalogName { get; init; }
    public required string Sku { get; init; }
    public required string Name { get; init; }
    public string? Category { get; init; }
    public string? ImageUrl { get; init; }
    public DateTimeOffset Created { get; init; }
}
