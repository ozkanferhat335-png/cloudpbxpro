using CloudPBX.Domain.Enums;

namespace CloudPBX.Domain.Entities;

public class WebhookEndpoint : TenantEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Url { get; private set; } = string.Empty;
    public string? Secret { get; private set; }
    public bool IsActive { get; private set; } = true;
    public string Events { get; private set; } = string.Empty; // JSON array of event types
    public int RetryCount { get; private set; } = 3;
    public int TimeoutSeconds { get; private set; } = 30;
    public string? AuthHeader { get; private set; }
    public string? AuthValue { get; private set; }
    public DateTime? LastTriggeredAt { get; private set; }
    public int TotalDeliveries { get; private set; }
    public int FailedDeliveries { get; private set; }

    public ICollection<WebhookDelivery> Deliveries { get; private set; } = new List<WebhookDelivery>();

    private WebhookEndpoint() { }

    public static WebhookEndpoint Create(Guid tenantId, string name, string url, string events, string? secret = null)
    {
        var endpoint = new WebhookEndpoint
        {
            Id = Guid.NewGuid(),
            Name = name,
            Url = url,
            Events = events,
            Secret = secret,
            CreatedAt = DateTime.UtcNow
        };
        endpoint.SetTenant(tenantId);
        return endpoint;
    }

    public void RecordDelivery(bool success)
    {
        TotalDeliveries++;
        if (!success) FailedDeliveries++;
        LastTriggeredAt = DateTime.UtcNow;
    }

    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
}

public class WebhookDelivery : TenantEntity
{
    public Guid WebhookEndpointId { get; private set; }
    public string EventType { get; private set; } = string.Empty;
    public string Payload { get; private set; } = string.Empty;
    public int? ResponseCode { get; private set; }
    public string? ResponseBody { get; private set; }
    public bool IsSuccess { get; private set; }
    public int AttemptCount { get; private set; } = 1;
    public DateTime DeliveredAt { get; private set; }
    public long DurationMs { get; private set; }
    public string? ErrorMessage { get; private set; }

    public WebhookEndpoint? WebhookEndpoint { get; private set; }

    private WebhookDelivery() { }

    public static WebhookDelivery Create(Guid tenantId, Guid endpointId, string eventType, string payload)
    {
        var delivery = new WebhookDelivery
        {
            Id = Guid.NewGuid(),
            WebhookEndpointId = endpointId,
            EventType = eventType,
            Payload = payload,
            DeliveredAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };
        delivery.SetTenant(tenantId);
        return delivery;
    }

    public void SetResult(bool success, int? responseCode, string? responseBody, long durationMs, string? error = null)
    {
        IsSuccess = success;
        ResponseCode = responseCode;
        ResponseBody = responseBody;
        DurationMs = durationMs;
        ErrorMessage = error;
    }
}
