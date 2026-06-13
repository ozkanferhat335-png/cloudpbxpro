using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using CloudPBX.Application.DTOs;
using CloudPBX.Application.Interfaces;
using CloudPBX.Domain.Entities;
using CloudPBX.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace CloudPBX.WebhookEngine.Services;

public class WebhookService : IWebhookService
{
    private readonly IUnitOfWork _uow;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<WebhookService> _logger;

    public WebhookService(IUnitOfWork uow, IHttpClientFactory httpClientFactory, ILogger<WebhookService> logger)
    {
        _uow = uow;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<IEnumerable<WebhookEndpointDto>> GetEndpointsAsync(Guid tenantId, CancellationToken ct = default)
    {
        var endpoints = await _uow.WebhookEndpoints.GetActiveByTenantAsync(tenantId, ct);
        return endpoints.Select(MapToDto);
    }

    public async Task<WebhookEndpointDto> CreateEndpointAsync(Guid tenantId, CreateWebhookEndpointRequest request, CancellationToken ct = default)
    {
        var eventsJson = JsonSerializer.Serialize(request.EventTypes);
        var secret = GenerateSecret();
        var endpoint = WebhookEndpoint.Create(tenantId, request.Description ?? request.Url, request.Url, eventsJson, secret);
        await _uow.WebhookEndpoints.AddAsync(endpoint, ct);
        await _uow.SaveChangesAsync(ct);
        return MapToDto(endpoint);
    }

    public async Task<WebhookEndpointDto> UpdateEndpointAsync(Guid id, UpdateWebhookEndpointRequest request, CancellationToken ct = default)
    {
        var endpoint = await _uow.WebhookEndpoints.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Webhook endpoint {id} not found.");

        if (request.IsActive) endpoint.Activate();
        else endpoint.Deactivate();

        _uow.WebhookEndpoints.Update(endpoint);
        await _uow.SaveChangesAsync(ct);
        return MapToDto(endpoint);
    }

    public async Task DeleteEndpointAsync(Guid id, CancellationToken ct = default)
    {
        var endpoint = await _uow.WebhookEndpoints.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Webhook endpoint {id} not found.");
        endpoint.SoftDelete();
        _uow.WebhookEndpoints.Update(endpoint);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task<IEnumerable<WebhookDeliveryDto>> GetDeliveriesAsync(Guid endpointId, CancellationToken ct = default)
    {
        var deliveries = await _uow.WebhookEndpoints.FindAsync(e => e.Id == endpointId, ct);
        // In production: use dedicated delivery repository
        return Enumerable.Empty<WebhookDeliveryDto>();
    }

    public async Task DispatchEventAsync(WebhookEventPayload payload, CancellationToken ct = default)
    {
        var endpoints = await _uow.WebhookEndpoints.GetByEventTypeAsync(
            payload.TenantId, payload.EventType, ct);

        var payloadJson = JsonSerializer.Serialize(payload, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        var tasks = endpoints.Select(endpoint => DeliverAsync(endpoint, payload.EventType, payloadJson, ct));
        await Task.WhenAll(tasks);
    }

    public async Task RetryDeliveryAsync(Guid deliveryId, CancellationToken ct = default)
    {
        _logger.LogInformation("Retrying webhook delivery {DeliveryId}", deliveryId);
        // In production: look up delivery and re-send
        await Task.CompletedTask;
    }

    private async Task DeliverAsync(WebhookEndpoint endpoint, string eventType, string payload, CancellationToken ct)
    {
        var delivery = WebhookDelivery.Create(endpoint.TenantId, endpoint.Id, eventType, payload);
        var sw = System.Diagnostics.Stopwatch.StartNew();

        try
        {
            var client = _httpClientFactory.CreateClient("webhook");
            client.Timeout = TimeSpan.FromSeconds(endpoint.TimeoutSeconds);

            var content = new StringContent(payload, Encoding.UTF8, "application/json");

            // Add HMAC signature
            if (!string.IsNullOrEmpty(endpoint.Secret))
            {
                var signature = ComputeHmacSignature(payload, endpoint.Secret);
                client.DefaultRequestHeaders.TryAddWithoutValidation("X-CloudPBX-Signature", signature);
            }

            var response = await client.PostAsync(endpoint.Url, content, ct);
            sw.Stop();

            var responseBody = await response.Content.ReadAsStringAsync(ct);
            delivery.SetResult(response.IsSuccessStatusCode, (int)response.StatusCode, responseBody, sw.ElapsedMilliseconds);
            endpoint.RecordDelivery(response.IsSuccessStatusCode);

            _logger.LogInformation("Webhook delivered to {Url}: {Status}", endpoint.Url, response.StatusCode);
        }
        catch (Exception ex)
        {
            sw.Stop();
            delivery.SetResult(false, null, null, sw.ElapsedMilliseconds, ex.Message);
            endpoint.RecordDelivery(false);
            _logger.LogError(ex, "Webhook delivery failed to {Url}", endpoint.Url);
        }

        await _uow.WebhookEndpoints.AddAsync(delivery as WebhookEndpoint ?? throw new InvalidOperationException(), ct);
        _uow.WebhookEndpoints.Update(endpoint);
        await _uow.SaveChangesAsync(ct);
    }

    private static string ComputeHmacSignature(string payload, string secret)
    {
        var key = Encoding.UTF8.GetBytes(secret);
        var data = Encoding.UTF8.GetBytes(payload);
        using var hmac = new HMACSHA256(key);
        return Convert.ToHexString(hmac.ComputeHash(data)).ToLowerInvariant();
    }

    private static string GenerateSecret()
        => Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));

    private static WebhookEndpointDto MapToDto(WebhookEndpoint e)
    {
        var events = string.IsNullOrEmpty(e.Events)
            ? Enumerable.Empty<string>()
            : JsonSerializer.Deserialize<IEnumerable<string>>(e.Events) ?? Enumerable.Empty<string>();

        return new WebhookEndpointDto(
            e.Id, e.TenantId, e.Url, e.Name, events, e.IsActive,
            e.TotalDeliveries, e.FailedDeliveries, e.LastTriggeredAt, e.CreatedAt
        );
    }
}
