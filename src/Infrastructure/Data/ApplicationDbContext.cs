using System.Reflection;
using InventoryIntelligence.Application.Common.Interfaces;
using InventoryIntelligence.Domain.Entities;
using InventoryIntelligence.Domain.ValueObjects;
using InventoryIntelligence.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace InventoryIntelligence.Infrastructure.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<TodoList> TodoLists => Set<TodoList>();

    public DbSet<TodoItem> TodoItems => Set<TodoItem>();

    public DbSet<Catalog> Catalogs => Set<Catalog>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<DetectionRequest> DetectionRequests => Set<DetectionRequest>();

    public DbSet<DetectionResult> DetectionResults => Set<DetectionResult>();

    public DbSet<ApiKey> ApiKeys => Set<ApiKey>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        // Ignore value objects - they are mapped via backing properties
        builder.Ignore<Confidence>();
        builder.Ignore<BoundingBox>();
        builder.Ignore<ModelVersion>();
    }
}
