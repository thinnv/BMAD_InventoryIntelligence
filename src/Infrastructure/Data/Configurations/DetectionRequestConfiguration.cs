using InventoryIntelligence.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventoryIntelligence.Infrastructure.Data.Configurations;

public class DetectionRequestConfiguration : IEntityTypeConfiguration<DetectionRequest>
{
    public void Configure(EntityTypeBuilder<DetectionRequest> builder)
    {
        builder.ToTable("DetectionRequests");

        builder.Property(d => d.ModelVersionValue)
            .HasColumnName("ModelVersion")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(d => d.Status)
            .IsRequired();

        builder.Property(d => d.ErrorMessage)
            .HasMaxLength(1000);

        builder.HasOne(d => d.Catalog)
            .WithMany()
            .HasForeignKey(d => d.CatalogId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(d => d.Results)
            .WithOne(r => r.DetectionRequest)
            .HasForeignKey(r => r.DetectionRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(d => d.Status);
        builder.HasIndex(d => d.Created);
        builder.HasIndex(d => d.CatalogId);
    }
}
