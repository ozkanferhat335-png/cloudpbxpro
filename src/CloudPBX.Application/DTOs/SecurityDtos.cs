using CloudPBX.Domain.Enums;

namespace CloudPBX.Application.DTOs;

public record IpBlacklistDto(
    Guid Id,
    string IpAddress,
    string? CidrRange,
    string? Reason,
    BlacklistType Type,
    bool IsActive,
    DateTime? ExpiresAt,
    Guid? TenantId,
    int FailedAttempts,
    DateTime CreatedAt
);

public record AddIpBlacklistRequest(
    string IpAddress,
    string? CidrRange,
    string? Reason,
    BlacklistType Type = BlacklistType.Manual,
    DateTime? ExpiresAt = null,
    Guid? TenantId = null
);

public record GeoBlockDto(
    Guid Id,
    string CountryCode,
    string? CountryName,
    bool IsBlocked,
    Guid? TenantId,
    string? Reason
);

public record AddGeoBlockRequest(
    string CountryCode,
    string? CountryName,
    string? Reason,
    Guid? TenantId = null
);

public record SecurityEventDto(
    Guid Id,
    string EventType,
    string? IpAddress,
    string? Username,
    string? Details,
    SecuritySeverity Severity,
    Guid? TenantId,
    bool IsBlocked,
    DateTime CreatedAt
);

public record SecurityDashboardDto(
    int TotalEventsToday,
    int BlockedAttemptsToday,
    int ActiveBlacklists,
    int GeoBlockedCountries,
    IEnumerable<SecurityEventDto> RecentEvents,
    IEnumerable<string> TopAttackerIps
);

public record RateLimitRuleDto(
    Guid Id,
    string Name,
    string? Description,
    RateLimitTarget Target,
    int MaxRequests,
    int WindowSeconds,
    bool IsActive
);
