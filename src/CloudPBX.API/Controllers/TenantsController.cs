using CloudPBX.Application.DTOs;
using CloudPBX.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloudPBX.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class TenantsController : ControllerBase
{
    private readonly ITenantService _tenantService;

    public TenantsController(ITenantService tenantService) => _tenantService = tenantService;

    [HttpGet]
    [Authorize(Roles = "SuperAdmin,ResellerAdmin")]
    public async Task<ActionResult<IEnumerable<TenantDto>>> GetAll(CancellationToken ct)
        => Ok(await _tenantService.GetAllAsync(ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TenantDto>> GetById(Guid id, CancellationToken ct)
    {
        try { return Ok(await _tenantService.GetByIdAsync(id, ct)); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpGet("by-domain/{domain}")]
    public async Task<ActionResult<TenantDto>> GetByDomain(string domain, CancellationToken ct)
    {
        try { return Ok(await _tenantService.GetByDomainAsync(domain, ct)); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpGet("by-reseller/{resellerId:guid}")]
    [Authorize(Roles = "SuperAdmin,ResellerAdmin")]
    public async Task<ActionResult<IEnumerable<TenantDto>>> GetByReseller(Guid resellerId, CancellationToken ct)
        => Ok(await _tenantService.GetByResellerAsync(resellerId, ct));

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,ResellerAdmin")]
    public async Task<ActionResult<TenantDto>> Create([FromBody] CreateTenantRequest request, CancellationToken ct)
    {
        try
        {
            var tenant = await _tenantService.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = tenant.Id }, tenant);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<TenantDto>> Update(Guid id, [FromBody] UpdateTenantRequest request, CancellationToken ct)
    {
        try { return Ok(await _tenantService.UpdateAsync(id, request, ct)); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPut("{id:guid}/plan")]
    [Authorize(Roles = "SuperAdmin,ResellerAdmin")]
    public async Task<IActionResult> SetPlan(Guid id, [FromBody] SetTenantPlanRequest request, CancellationToken ct)
    {
        try { await _tenantService.SetPlanAsync(id, request, ct); return NoContent(); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPost("{id:guid}/suspend")]
    [Authorize(Roles = "SuperAdmin,ResellerAdmin")]
    public async Task<IActionResult> Suspend(Guid id, CancellationToken ct)
    {
        try { await _tenantService.SuspendAsync(id, ct); return NoContent(); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPost("{id:guid}/activate")]
    [Authorize(Roles = "SuperAdmin,ResellerAdmin")]
    public async Task<IActionResult> Activate(Guid id, CancellationToken ct)
    {
        try { await _tenantService.ActivateAsync(id, ct); return NoContent(); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        try { await _tenantService.DeleteAsync(id, ct); return NoContent(); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpGet("{id:guid}/stats")]
    public async Task<ActionResult<TenantStatsDto>> GetStats(Guid id, CancellationToken ct)
    {
        try { return Ok(await _tenantService.GetStatsAsync(id, ct)); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPost("{id:guid}/webhook")]
    public async Task<IActionResult> SetWebhook(Guid id, [FromBody] SetWebhookRequest request, CancellationToken ct)
    {
        try { await _tenantService.SetWebhookAsync(id, request.Url, request.Secret, ct); return NoContent(); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPost("{id:guid}/enable-ai")]
    [Authorize(Roles = "SuperAdmin,ResellerAdmin")]
    public async Task<IActionResult> EnableAi(Guid id, CancellationToken ct)
    {
        try { await _tenantService.EnableAiAsync(id, ct); return NoContent(); }
        catch (KeyNotFoundException) { return NotFound(); }
    }
}

public record SetWebhookRequest(string? Url, string? Secret);
