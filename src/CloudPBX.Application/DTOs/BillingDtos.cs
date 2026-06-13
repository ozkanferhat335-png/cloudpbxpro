using CloudPBX.Domain.Enums;

namespace CloudPBX.Application.DTOs;

public record BillingPlanDto(
    Guid Id,
    string Name,
    string? Description,
    BillingPlanType Type,
    decimal BasePrice,
    decimal PricePerUser,
    decimal PricePerMinute,
    int IncludedMinutes,
    int MaxExtensions,
    int MaxConcurrentCalls,
    int MaxDids,
    bool RecordingIncluded,
    bool AiIncluded,
    bool IsActive,
    bool IsPublic,
    string? Currency,
    int StorageGb
);

public record CreateBillingPlanRequest(
    string Name,
    string? Description,
    BillingPlanType Type,
    decimal BasePrice,
    decimal PricePerUser,
    decimal PricePerMinute,
    int IncludedMinutes,
    int MaxExtensions,
    int MaxConcurrentCalls,
    int MaxDids,
    bool RecordingIncluded = false,
    bool AiIncluded = false,
    string? Currency = "USD",
    int StorageGb = 10
);

public record SubscriptionDto(
    Guid Id,
    Guid TenantId,
    Guid BillingPlanId,
    string BillingPlanName,
    SubscriptionStatus Status,
    DateTime StartDate,
    DateTime? EndDate,
    DateTime NextBillingDate,
    decimal Amount,
    string? Currency,
    bool AutoRenew,
    int UserCount,
    int MinuteUsage,
    decimal OverageAmount
);

public record CreateSubscriptionRequest(
    Guid TenantId,
    Guid BillingPlanId,
    bool AutoRenew = true
);

public record InvoiceDto(
    Guid Id,
    Guid TenantId,
    Guid SubscriptionId,
    string InvoiceNumber,
    InvoiceStatus Status,
    DateTime IssuedAt,
    DateTime DueDate,
    DateTime? PaidAt,
    decimal SubTotal,
    decimal TaxAmount,
    decimal TotalAmount,
    string? Currency,
    string? Notes,
    string? PaymentMethod,
    IEnumerable<InvoiceItemDto> Items
);

public record InvoiceItemDto(
    Guid Id,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    decimal Total
);

public record PayInvoiceRequest(
    string? PaymentMethod,
    string? PaymentReference
);

public record BillingOverviewDto(
    SubscriptionDto? ActiveSubscription,
    IEnumerable<InvoiceDto> RecentInvoices,
    decimal TotalPaid,
    decimal OutstandingAmount,
    int MinuteUsageThisMonth
);
