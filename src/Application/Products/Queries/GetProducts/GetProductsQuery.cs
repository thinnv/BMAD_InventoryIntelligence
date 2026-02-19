using InventoryIntelligence.Application.Common.Interfaces;
using InventoryIntelligence.Application.Common.Mappings;
using InventoryIntelligence.Application.Common.Models;
using InventoryIntelligence.Application.Common.Security;

namespace InventoryIntelligence.Application.Products.Queries.GetProducts;

[Authorize]
public record GetProductsQuery : IRequest<PaginatedList<ProductDto>>
{
    public int? CatalogId { get; init; }
    public string? Category { get; init; }
    public string? SearchTerm { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}

public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, PaginatedList<ProductDto>>
{
    private readonly IApplicationDbContext _context;

    public GetProductsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async ValueTask<PaginatedList<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Products
            .Include(p => p.Catalog)
            .AsQueryable();

        if (request.CatalogId.HasValue)
        {
            query = query.Where(p => p.CatalogId == request.CatalogId.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.Category))
        {
            query = query.Where(p => p.Category == request.Category);
        }

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.ToLower();
            query = query.Where(p =>
                p.Sku.ToLower().Contains(term) ||
                p.Name.ToLower().Contains(term));
        }

        return await query
            .OrderBy(p => p.Name)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                CatalogId = p.CatalogId,
                CatalogName = p.Catalog.Name,
                Sku = p.Sku,
                Name = p.Name,
                Category = p.Category,
                ImageUrl = p.ImageUrl,
                Created = p.Created
            })
            .PaginatedListAsync(request.PageNumber, request.PageSize);
    }
}
