using InventoryIntelligence.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventoryIntelligence.Infrastructure.Data.Configurations;

public class CatalogConfiguration : IEntityTypeConfiguration<Catalog>
{
    public void Configure(EntityTypeBuilder<Catalog> builder)
    {
        builder.ToTable("Catalogs");

        builder.Property(c => c.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(c => c.Description)
            .HasMaxLength(1000);

        builder.Property(c => c.IsActive)
            .HasDefaultValue(true);

        builder.HasMany(c => c.Products)
            .WithOne(p => p.Catalog)
            .HasForeignKey(p => p.CatalogId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(c => c.Name);
        builder.HasIndex(c => c.IsActive);
    }
}
