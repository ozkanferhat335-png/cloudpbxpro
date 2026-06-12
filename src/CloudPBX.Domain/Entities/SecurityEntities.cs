using CloudPBX.Domain.Enums;

namespace CloudPBX.Domain.Entities;

public class IpBlacklist : BaseEntity
{
    public string IpAddress { get; private set; } = string.Empty;
    public string? CidrRange { get; private set; }
    public string? Reason { get; private set; }
    public BlacklistType Type { get; private set; } = BlacklistType.Manual;
    public bool IsActive { get; private set; } = true;
    public DateTime? ExpiresAt { get; private set; }
    public Guid? TenantId { get; private set; }
    public int FailedAttempts { get; private set; }

    private IpBlacklist() { }

    public static IpBlacklist Create(string ip, string? reason = null, BlacklistType type = BlacklistType.Manual, Guid? tenantId = null)
    {
        return new IpBlacklist
        {
            Id = Guid.NewGuid(),
            IpAddress = ip,
            Reason = reason,
            Type = type,
            TenantId = tenantId,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void IncrementAttempts() => FailedAttempts++;
    public void SetExpiry(DateTime expiry) => ExpiresAt = expiry;
    public bool IsExpired() => ExpiresAt.HasValue && ExpiresAt.Value < DateTime.UtcNow;
    public void Deactivate() => IsActive = false;
}

public class RateLimitRule : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public RateLimitTarget Target { get; private set; }
    public int MaxRequests { get; private set; }
    public int WindowSeconds { get; private set; }
    public string? Action { get; private set; } = "block";
    public bool IsActive { get; private set; } = true;
    public Guid? TenantId { get; private set; }

    private RateLimitRule() { }

    public static RateLimitRule Create(string name, RateLimitTarget target, int maxRequests, int windowSeconds)
    {
        return new RateLimitRule
        {
            Id = Guid.NewGuid(),
            Name = name,
            Target = target,
            MaxRequests = maxRequests,
            WindowSeconds = windowSeconds,
            CreatedAt = DateTime.UtcNow
        };
    }
}

public class SecurityEvent : BaseEntity
{
    public string EventType { get; private set; } = string.Empty;
    public string? IpAddress { get; private set; }
    public string? Username { get; private set; }
    public string? Details { get; private set; }
    public SecuritySeverity Severity { get; private set; }
    public Guid? TenantId { get; private set; }
    public bool IsBlocked { get; private set; }

    private SecurityEvent() { }

    public static SecurityEvent Create(string eventType, string? ip, string? username,
        SecuritySeverity severity, string? details = null, Guid? tenantId = null, bool isBlocked = false)
    {
        return new SecurityEvent
        {
            Id = Guid.NewGuid(),
            EventType = eventType,
            IpAddress = ip,
            Username = username,
            Severity = severity,
            Details = details,
            TenantId = tenantId,
            IsBlocked = isBlocked,
            CreatedAt = DateTime.UtcNow
        };
    }
}

public class GeoBlock : BaseEntity
{
    public string CountryCode { get; private set; } = string.Empty;
    public string? CountryName { get; private set; }
    public bool IsBlocked { get; private set; } = true;
    public Guid? TenantId { get; private set; }
    public string? Reason { get; private set; }

    private GeoBlock() { }

    public static GeoBlock Create(string countryCode, string? countryName = null, Guid? tenantId = null)
    {
        return new GeoBlock
        {
            Id = Guid.NewGuid(),
            CountryCode = countryCode.ToUpperInvariant(),
            CountryName = countryName,
            TenantId = tenantId,
            CreatedAt = DateTime.UtcNow
        };
    }
}
