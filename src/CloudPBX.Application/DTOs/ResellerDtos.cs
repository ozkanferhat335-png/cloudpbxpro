using CloudPBX.Domain.Enums;

namespace CloudPBX.Application.DTOs;

public record ResellerDto(
    Guid Id,
    string Name,
    string? Description,
    string? ContactEmail,
    string? ContactPhone,
    string? Website,
    string? LogoUrl,
    ResellerStatus Status,
    int MaxTenants,
    decimal CommissionRate,
    string? BillingEmail,
    string? Country,
    string? ApiKey,
    string? WhiteLabelDomain,
    bool WhiteLabelEnabled,
    int TenantCount,
    DateTime CreatedAt
);

public record CreateResellerRequest(
    string Name,
    string? Description,
    string? ContactEmail,
    string? ContactPhone,
    string? Website,
    string? Country,
    int MaxTenants = 50,
    decimal CommissionRate = 0.20m
);

public record UpdateResellerRequest(
    string Name,
    string? Description,
    string? ContactEmail,
    string? ContactPhone,
    string? Website
);

public record ResellerStatsDto(
    int TotalTenants,
    int ActiveTenants,
    int SuspendedTenants,
    decimal TotalRevenue,
    decimal CommissionEarned
);
