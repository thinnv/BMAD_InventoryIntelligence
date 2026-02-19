using InventoryIntelligence.Application.Common.Interfaces;
using InventoryIntelligence.Application.Common.Security;
using InventoryIntelligence.Domain.Exceptions;

namespace InventoryIntelligence.Application.Catalogs.Commands.UpdateCatalog;

[Authorize]
public record UpdateCatalogCommand : IRequest
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
    public bool IsActive { get; init; }
}

public class UpdateCatalogCommandHandler : IRequestHandler<UpdateCatalogCommand>
{
    private readonly IApplicationDbContext _context;

    public UpdateCatalogCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async ValueTask<Unit> Handle(UpdateCatalogCommand request, CancellationToken cancellationToken)
    {
        var catalog = await _context.Catalogs.FindAsync([request.Id], cancellationToken);

        if (catalog is null)
        {
            throw new CatalogNotFoundException(request.Id);
        }

        catalog.Name = request.Name;
        catalog.Description = request.Description;
        catalog.IsActive = request.IsActive;

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
