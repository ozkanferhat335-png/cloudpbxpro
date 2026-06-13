using CloudPBX.Domain.Enums;

namespace CloudPBX.Application.DTOs;

public record TenantDto(
    Guid Id,
    string Name,
    string Domain,
    string? Description,
    TenantStatus Status,
    TenantPlan Plan,
    int MaxExtensions,
    int MaxConcurrentCalls,
    int MaxDids,
    string? SipDomain,
    string? TimeZone,
    string? Language,
    string? Country,
    Guid? ResellerId,
    bool RecordingEnabled,
    bool AiEnabled,
    DateTime CreatedAt,
    DateTime? SubscriptionEndsAt
);

public record CreateTenantRequest(
    string Name,
    string Domain,
    string? Description,
    string? TimeZone,
    string? Language,
    string? Country,
    Guid? ResellerId,
    TenantPlan Plan = TenantPlan.Basic
);

public record UpdateTenantRequest(
    string Name,
    string? Description,
    string? TimeZone,
    string? Language,
    string? Country
);

public record SetTenantPlanRequest(
    TenantPlan Plan,
    int MaxExtensions,
    int MaxConcurrentCalls,
    int MaxDids
);

public record TenantStatsDto(
    int TotalExtensions,
    int ActiveRegistrations,
    int TodayCalls,
    int ActiveCalls,
    int TotalDids,
    int TotalQueues,
    int TotalIvrMenus
);
