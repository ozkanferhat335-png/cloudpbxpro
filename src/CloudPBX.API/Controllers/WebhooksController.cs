using CloudPBX.Application.DTOs;
using CloudPBX.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloudPBX.API.Controllers;

[ApiController]
[Route("api/tenants/{tenantId:guid}/webhooks")]
[Authorize]
[Produces("application/json")]
public class WebhooksController : ControllerBase
{
    private readonly IWebhookService _webhookService;

    public WebhooksController(IWebhookService webhookService) => _webhookService = webhookService;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<WebhookEndpointDto>>> GetAll(Guid tenantId, CancellationToken ct)
        => Ok(await _webhookService.GetEndpointsAsync(tenantId, ct));

    [HttpPost]
    public async Task<ActionResult<WebhookEndpointDto>> Create(Guid tenantId, [FromBody] CreateWebhookEndpointRequest request, CancellationToken ct)
    {
        var endpoint = await _webhookService.CreateEndpointAsync(tenantId, request, ct);
        return Ok(endpoint);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<WebhookEndpointDto>> Update(Guid tenantId, Guid id, [FromBody] UpdateWebhookEndpointRequest request, CancellationToken ct)
    {
        try { return Ok(await _webhookService.UpdateEndpointAsync(id, request, ct)); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid tenantId, Guid id, CancellationToken ct)
    {
        try { await _webhookService.DeleteEndpointAsync(id, ct); return NoContent(); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpGet("{id:guid}/deliveries")]
    public async Task<ActionResult<IEnumerable<WebhookDeliveryDto>>> GetDeliveries(Guid tenantId, Guid id, CancellationToken ct)
        => Ok(await _webhookService.GetDeliveriesAsync(id, ct));

    [HttpPost("deliveries/{deliveryId:guid}/retry")]
    public async Task<IActionResult> RetryDelivery(Guid tenantId, Guid deliveryId, CancellationToken ct)
    {
        await _webhookService.RetryDeliveryAsync(deliveryId, ct);
        return NoContent();
    }
}
