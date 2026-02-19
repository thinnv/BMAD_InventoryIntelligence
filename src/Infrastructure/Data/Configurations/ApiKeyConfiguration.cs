using InventoryIntelligence.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventoryIntelligence.Infrastructure.Data.Configurations;

public class ApiKeyConfiguration : IEntityTypeConfiguration<ApiKey>
{
    public void Configure(EntityTypeBuilder<ApiKey> builder)
    {
        builder.ToTable("ApiKeys");

        builder.Property(a => a.KeyHash)
            .HasMaxLength(64) // SHA-256 hex string
            .IsRequired();

        builder.Property(a => a.KeyPrefix)
            .HasMaxLength(8)
            .IsRequired();

        builder.Property(a => a.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(a => a.Tier)
            .IsRequired();

        builder.Property(a => a.IsActive)
            .HasDefaultValue(true);

        builder.HasIndex(a => a.KeyHash)
            .IsUnique()
            .HasDatabaseName("UQ_ApiKeys_KeyHash");

        builder.HasIndex(a => a.KeyPrefix);
        builder.HasIndex(a => a.IsActive);
    }
}
