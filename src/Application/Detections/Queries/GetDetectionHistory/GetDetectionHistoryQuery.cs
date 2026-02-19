using InventoryIntelligence.Application.Common.Interfaces;
using InventoryIntelligence.Application.Common.Mappings;
using InventoryIntelligence.Application.Common.Models;
using InventoryIntelligence.Application.Common.Security;
using InventoryIntelligence.Domain.Enums;

namespace InventoryIntelligence.Application.Detections.Queries.GetDetectionHistory;

[Authorize]
public record GetDetectionHistoryQuery : IRequest<PaginatedList<DetectionHistoryDto>>
{
    public int? CatalogId { get; init; }
    public DetectionStatus? Status { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}

public class GetDetectionHistoryQueryHandler : IRequestHandler<GetDetectionHistoryQuery, PaginatedList<DetectionHistoryDto>>
{
    private readonly IApplicationDbContext _context;

    public GetDetectionHistoryQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async ValueTask<PaginatedList<DetectionHistoryDto>> Handle(GetDetectionHistoryQuery request, CancellationToken cancellationToken)
    {
        var query = _context.DetectionRequests
            .Include(d => d.Catalog)
            .Include(d => d.Results)
            .AsQueryable();

        if (request.CatalogId.HasValue)
        {
            query = query.Where(d => d.CatalogId == request.CatalogId.Value);
        }

        if (request.Status.HasValue)
        {
            query = query.Where(d => d.Status == request.Status.Value);
        }

        return await query
            .OrderByDescending(d => d.Created)
            .Select(d => new DetectionHistoryDto
            {
                Id = d.Id,
                CatalogId = d.CatalogId,
                CatalogName = d.Catalog.Name,
                Status = d.Status.ToString(),
                ModelVersion = d.ModelVersionValue,
                ResultCount = d.Results.Count,
                ErrorMessage = d.ErrorMessage,
                Created = d.Created
            })
            .PaginatedListAsync(request.PageNumber, request.PageSize);
    }
}
