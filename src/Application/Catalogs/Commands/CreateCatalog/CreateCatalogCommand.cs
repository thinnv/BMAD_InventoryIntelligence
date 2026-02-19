using InventoryIntelligence.Application.Common.Interfaces;
using InventoryIntelligence.Application.Common.Security;
using InventoryIntelligence.Domain.Entities;
using InventoryIntelligence.Domain.Events;

namespace InventoryIntelligence.Application.Catalogs.Commands.CreateCatalog;

[Authorize]
public record CreateCatalogCommand : IRequest<int>
{
    public required string Name { get; init; }
    public string? Description { get; init; }
}

public class CreateCatalogCommandHandler : IRequestHandler<CreateCatalogCommand, int>
{
    private readonly IApplicationDbContext _context;

    public CreateCatalogCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async ValueTask<int> Handle(CreateCatalogCommand request, CancellationToken cancellationToken)
    {
        var catalog = new Catalog
        {
            Name = request.Name,
            Description = request.Description
        };

        catalog.AddDomainEvent(new CatalogCreatedEvent(catalog));

        _context.Catalogs.Add(catalog);
        await _context.SaveChangesAsync(cancellationToken);

        return catalog.Id;
    }
}
