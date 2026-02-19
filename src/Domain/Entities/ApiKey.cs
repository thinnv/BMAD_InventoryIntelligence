namespace InventoryIntelligence.Domain.Entities;

public class ApiKey : BaseAuditableEntity
{
    public string KeyHash { get; set; } = null!;

    public string KeyPrefix { get; set; } = null!;

    public string Name { get; set; } = null!;

    public ApiKeyTier Tier { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTimeOffset? ExpiresAt { get; set; }

    public DateTimeOffset? LastUsedAt { get; set; }

    public static ApiKey Create(string keyHash, string keyPrefix, string name, ApiKeyTier tier = ApiKeyTier.Trial)
    {
        return new ApiKey
        {
            KeyHash = keyHash,
            KeyPrefix = keyPrefix,
            Name = name,
            Tier = tier,
            IsActive = true
        };
    }

    public void UpdateLastUsed()
    {
        LastUsedAt = DateTimeOffset.UtcNow;
    }

    public void Revoke()
    {
        IsActive = false;
    }

    public bool IsExpired => ExpiresAt.HasValue && ExpiresAt.Value < DateTimeOffset.UtcNow;

    public bool IsValid => IsActive && !IsExpired;
}
