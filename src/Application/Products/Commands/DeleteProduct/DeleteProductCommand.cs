using InventoryIntelligence.Application.Common.Interfaces;
using InventoryIntelligence.Application.Common.Security;

namespace InventoryIntelligence.Application.Products.Commands.DeleteProduct;

[Authorize]
public record DeleteProductCommand(int Id) : IRequest;

public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand>
{
    private readonly IApplicationDbContext _context;

    public DeleteProductCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async ValueTask<Unit> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _context.Products.FindAsync([request.Id], cancellationToken);

        Guard.Against.NotFound(request.Id, product);

        _context.Products.Remove(product);
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
