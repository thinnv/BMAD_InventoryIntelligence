using InventoryIntelligence.Application.Common.Interfaces;
using InventoryIntelligence.Application.Common.Security;

namespace InventoryIntelligence.Application.Products.Commands.UpdateProduct;

[Authorize]
public record UpdateProductCommand : IRequest
{
    public int Id { get; init; }
    public required string Sku { get; init; }
    public required string Name { get; init; }
    public string? Category { get; init; }
    public string? ImageUrl { get; init; }
}

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand>
{
    private readonly IApplicationDbContext _context;

    public UpdateProductCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async ValueTask<Unit> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _context.Products.FindAsync([request.Id], cancellationToken);

        Guard.Against.NotFound(request.Id, product);

        product.Sku = request.Sku;
        product.Name = request.Name;
        product.Category = request.Category;
        product.ImageUrl = request.ImageUrl;

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
