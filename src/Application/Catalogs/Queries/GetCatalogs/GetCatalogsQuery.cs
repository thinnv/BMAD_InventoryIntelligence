using InventoryIntelligence.Application.Common.Interfaces;
using InventoryIntelligence.Application.Common.Security;

namespace InventoryIntelligence.Application.Catalogs.Queries.GetCatalogs;

[Authorize]
public record GetCatalogsQuery : IRequest<IReadOnlyList<CatalogBriefDto>>
{
    public bool? IsActive { get; init; }
}

public class GetCatalogsQueryHandler : IRequestHandler<GetCatalogsQuery, IReadOnlyList<CatalogBriefDto>>
{
    private readonly IApplicationDbContext _context;

    public GetCatalogsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async ValueTask<IReadOnlyList<CatalogBriefDto>> Handle(GetCatalogsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Catalogs.AsQueryable();

        if (request.IsActive.HasValue)
        {
            query = query.Where(c => c.IsActive == request.IsActive.Value);
        }

        return await query
            .OrderBy(c => c.Name)
            .Select(c => new CatalogBriefDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                IsActive = c.IsActive,
                ProductCount = c.Products.Count,
                Created = c.Created
            })
            .ToListAsync(cancellationToken);
    }
}
