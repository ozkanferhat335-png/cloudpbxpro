using CloudPBX.Application.DTOs;

namespace CloudPBX.Application.Interfaces;

public interface IWebhookService
{
    Task<IEnumerable<WebhookEndpointDto>> GetEndpointsAsync(Guid tenantId, CancellationToken ct = default);
    Task<WebhookEndpointDto> CreateEndpointAsync(Guid tenantId, CreateWebhookEndpointRequest request, CancellationToken ct = default);
    Task<WebhookEndpointDto> UpdateEndpointAsync(Guid id, UpdateWebhookEndpointRequest request, CancellationToken ct = default);
    Task DeleteEndpointAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<WebhookDeliveryDto>> GetDeliveriesAsync(Guid endpointId, CancellationToken ct = default);
    Task DispatchEventAsync(WebhookEventPayload payload, CancellationToken ct = default);
    Task RetryDeliveryAsync(Guid deliveryId, CancellationToken ct = default);
}
