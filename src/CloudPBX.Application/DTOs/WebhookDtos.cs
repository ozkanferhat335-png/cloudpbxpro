using CloudPBX.Domain.Enums;

namespace CloudPBX.Application.DTOs;

public record WebhookEndpointDto(
    Guid Id,
    Guid TenantId,
    string Url,
    string? Description,
    IEnumerable<string> EventTypes,
    bool IsActive,
    int TotalDeliveries,
    int FailedDeliveries,
    DateTime? LastDeliveredAt,
    DateTime CreatedAt
);

public record CreateWebhookEndpointRequest(
    string Url,
    string? Description,
    IEnumerable<string> EventTypes
);

public record UpdateWebhookEndpointRequest(
    string Url,
    string? Description,
    IEnumerable<string> EventTypes,
    bool IsActive
);

public record WebhookDeliveryDto(
    Guid Id,
    Guid WebhookEndpointId,
    string EventType,
    string Payload,
    int HttpStatusCode,
    bool IsSuccess,
    string? ErrorMessage,
    int AttemptCount,
    DateTime DeliveredAt
);

public record WebhookEventPayload(
    string EventType,
    Guid TenantId,
    DateTime Timestamp,
    object Data
);
