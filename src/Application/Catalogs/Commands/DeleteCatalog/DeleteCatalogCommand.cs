using InventoryIntelligence.Application.Common.Interfaces;
using InventoryIntelligence.Application.Common.Security;
using InventoryIntelligence.Domain.Exceptions;

namespace InventoryIntelligence.Application.Catalogs.Commands.DeleteCatalog;

[Authorize]
public record DeleteCatalogCommand(int Id) : IRequest;

public class DeleteCatalogCommandHandler : IRequestHandler<DeleteCatalogCommand>
{
    private readonly IApplicationDbContext _context;

    public DeleteCatalogCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async ValueTask<Unit> Handle(DeleteCatalogCommand request, CancellationToken cancellationToken)
    {
        var catalog = await _context.Catalogs
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (catalog is null)
        {
            throw new CatalogNotFoundException(request.Id);
        }

        _context.Catalogs.Remove(catalog);
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
