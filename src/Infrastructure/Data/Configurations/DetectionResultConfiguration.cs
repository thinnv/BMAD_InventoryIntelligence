using InventoryIntelligence.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventoryIntelligence.Infrastructure.Data.Configurations;

public class DetectionResultConfiguration : IEntityTypeConfiguration<DetectionResult>
{
    public void Configure(EntityTypeBuilder<DetectionResult> builder)
    {
        builder.ToTable("DetectionResults");

        builder.Property(r => r.DetectedLabel)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(r => r.ConfidenceValue)
            .HasColumnName("Confidence")
            .IsRequired();

        builder.Property(r => r.BoundingBoxX)
            .HasColumnName("BoundingBoxX")
            .IsRequired();

        builder.Property(r => r.BoundingBoxY)
            .HasColumnName("BoundingBoxY")
            .IsRequired();

        builder.Property(r => r.BoundingBoxWidth)
            .HasColumnName("BoundingBoxWidth")
            .IsRequired();

        builder.Property(r => r.BoundingBoxHeight)
            .HasColumnName("BoundingBoxHeight")
            .IsRequired();

        builder.HasOne(r => r.Product)
            .WithMany()
            .HasForeignKey(r => r.ProductId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(r => r.DetectionRequestId);
        builder.HasIndex(r => r.ProductId);
        builder.HasIndex(r => r.DetectedLabel);
    }
}
