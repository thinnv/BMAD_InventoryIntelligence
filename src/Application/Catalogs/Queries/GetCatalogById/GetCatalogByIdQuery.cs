using InventoryIntelligence.Application.Common.Interfaces;
using InventoryIntelligence.Application.Common.Security;
using InventoryIntelligence.Domain.Exceptions;

namespace InventoryIntelligence.Application.Catalogs.Queries.GetCatalogById;

[Authorize]
public record GetCatalogByIdQuery(int Id) : IRequest<CatalogDto>;

public class GetCatalogByIdQueryHandler : IRequestHandler<GetCatalogByIdQuery, CatalogDto>
{
    private readonly IApplicationDbContext _context;

    public GetCatalogByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async ValueTask<CatalogDto> Handle(GetCatalogByIdQuery request, CancellationToken cancellationToken)
    {
        var catalog = await _context.Catalogs
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (catalog is null)
        {
            throw new CatalogNotFoundException(request.Id);
        }

        return new CatalogDto
        {
            Id = catalog.Id,
            Name = catalog.Name,
            Description = catalog.Description,
            IsActive = catalog.IsActive,
            Products = catalog.Products.Select(p => new ProductBriefDto
            {
                Id = p.Id,
                Sku = p.Sku,
                Name = p.Name,
                Category = p.Category
            }).ToList(),
            Created = catalog.Created,
            LastModified = catalog.LastModified
        };
    }
}
