using InventoryIntelligence.Domain.Events;

namespace InventoryIntelligence.Domain.Entities;

public class Catalog : BaseAuditableEntity
{
    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    private readonly List<Product> _products = new();
    public IReadOnlyCollection<Product> Products => _products.AsReadOnly();

    public static Catalog Create(string name, string? description = null)
    {
        var catalog = new Catalog
        {
            Name = name,
            Description = description,
            IsActive = true
        };

        catalog.AddDomainEvent(new CatalogCreatedEvent(catalog));

        return catalog;
    }

    public void AddProduct(Product product)
    {
        _products.Add(product);
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void Activate()
    {
        IsActive = true;
    }
}
