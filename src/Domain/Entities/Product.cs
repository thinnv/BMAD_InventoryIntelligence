namespace InventoryIntelligence.Domain.Entities;

public class Product : BaseAuditableEntity
{
    public int CatalogId { get; set; }

    public string Sku { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Category { get; set; }

    public string? ImageUrl { get; set; }

    public Catalog Catalog { get; set; } = null!;

    public static Product Create(int catalogId, string sku, string name, string? category = null, string? imageUrl = null)
    {
        return new Product
        {
            CatalogId = catalogId,
            Sku = sku,
            Name = name,
            Category = category,
            ImageUrl = imageUrl
        };
    }
}
