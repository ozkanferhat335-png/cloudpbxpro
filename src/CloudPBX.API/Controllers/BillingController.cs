using CloudPBX.Application.DTOs;
using CloudPBX.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloudPBX.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class BillingController : ControllerBase
{
    private readonly IBillingService _billingService;

    public BillingController(IBillingService billingService) => _billingService = billingService;

    // Plans
    [HttpGet("plans")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<BillingPlanDto>>> GetPlans(CancellationToken ct)
        => Ok(await _billingService.GetPlansAsync(ct));

    [HttpGet("plans/{id:guid}")]
    public async Task<ActionResult<BillingPlanDto>> GetPlan(Guid id, CancellationToken ct)
    {
        try { return Ok(await _billingService.GetPlanByIdAsync(id, ct)); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPost("plans")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<ActionResult<BillingPlanDto>> CreatePlan([FromBody] CreateBillingPlanRequest request, CancellationToken ct)
    {
        var plan = await _billingService.CreatePlanAsync(request, ct);
        return CreatedAtAction(nameof(GetPlan), new { id = plan.Id }, plan);
    }

    [HttpDelete("plans/{id:guid}")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> DeletePlan(Guid id, CancellationToken ct)
    {
        try { await _billingService.DeletePlanAsync(id, ct); return NoContent(); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    // Subscriptions
    [HttpGet("subscriptions/{tenantId:guid}")]
    public async Task<ActionResult<SubscriptionDto?>> GetSubscription(Guid tenantId, CancellationToken ct)
        => Ok(await _billingService.GetActiveSubscriptionAsync(tenantId, ct));

    [HttpPost("subscriptions")]
    [Authorize(Roles = "SuperAdmin,ResellerAdmin")]
    public async Task<ActionResult<SubscriptionDto>> CreateSubscription([FromBody] CreateSubscriptionRequest request, CancellationToken ct)
    {
        try
        {
            var sub = await _billingService.CreateSubscriptionAsync(request, ct);
            return Ok(sub);
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    [HttpPost("subscriptions/{id:guid}/cancel")]
    [Authorize(Roles = "SuperAdmin,ResellerAdmin")]
    public async Task<IActionResult> CancelSubscription(Guid id, CancellationToken ct)
    {
        try { await _billingService.CancelSubscriptionAsync(id, ct); return NoContent(); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    // Invoices
    [HttpGet("invoices/{tenantId:guid}")]
    public async Task<ActionResult<IEnumerable<InvoiceDto>>> GetInvoices(Guid tenantId, CancellationToken ct)
        => Ok(await _billingService.GetInvoicesAsync(tenantId, ct));

    [HttpGet("invoices/detail/{id:guid}")]
    public async Task<ActionResult<InvoiceDto>> GetInvoice(Guid id, CancellationToken ct)
    {
        try { return Ok(await _billingService.GetInvoiceByIdAsync(id, ct)); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPost("invoices/{subscriptionId:guid}/generate")]
    [Authorize(Roles = "SuperAdmin,ResellerAdmin")]
    public async Task<ActionResult<InvoiceDto>> GenerateInvoice(Guid subscriptionId, CancellationToken ct)
    {
        try { return Ok(await _billingService.GenerateInvoiceAsync(subscriptionId, ct)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    [HttpPost("invoices/{id:guid}/pay")]
    [Authorize(Roles = "SuperAdmin,ResellerAdmin")]
    public async Task<IActionResult> PayInvoice(Guid id, [FromBody] PayInvoiceRequest request, CancellationToken ct)
    {
        try { await _billingService.PayInvoiceAsync(id, request, ct); return NoContent(); }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpGet("overview/{tenantId:guid}")]
    public async Task<ActionResult<BillingOverviewDto>> GetOverview(Guid tenantId, CancellationToken ct)
        => Ok(await _billingService.GetOverviewAsync(tenantId, ct));
}
