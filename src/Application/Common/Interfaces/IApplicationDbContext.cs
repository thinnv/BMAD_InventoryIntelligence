using InventoryIntelligence.Domain.Entities;

namespace InventoryIntelligence.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<TodoList> TodoLists { get; }

    DbSet<TodoItem> TodoItems { get; }

    DbSet<Catalog> Catalogs { get; }

    DbSet<Product> Products { get; }

    DbSet<DetectionRequest> DetectionRequests { get; }

    DbSet<DetectionResult> DetectionResults { get; }

    DbSet<ApiKey> ApiKeys { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
