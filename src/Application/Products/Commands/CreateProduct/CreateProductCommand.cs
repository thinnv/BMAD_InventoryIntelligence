using InventoryIntelligence.Application.Common.Interfaces;
using InventoryIntelligence.Application.Common.Security;
using InventoryIntelligence.Domain.Entities;
using InventoryIntelligence.Domain.Exceptions;

namespace InventoryIntelligence.Application.Products.Commands.CreateProduct;

[Authorize]
public record CreateProductCommand : IRequest<int>
{
    public int CatalogId { get; init; }
    public required string Sku { get; init; }
    public required string Name { get; init; }
    public string? Category { get; init; }
    public string? ImageUrl { get; init; }
}

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, int>
{
    private readonly IApplicationDbContext _context;

    public CreateProductCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async ValueTask<int> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var catalogExists = await _context.Catalogs
            .AnyAsync(c => c.Id == request.CatalogId, cancellationToken);

        if (!catalogExists)
        {
            throw new CatalogNotFoundException(request.CatalogId);
        }

        var product = new Product
        {
            CatalogId = request.CatalogId,
            Sku = request.Sku,
            Name = request.Name,
            Category = request.Category,
            ImageUrl = request.ImageUrl
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken);

        return product.Id;
    }
}
