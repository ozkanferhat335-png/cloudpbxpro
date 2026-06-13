using CloudPBX.Application.DTOs;
using CloudPBX.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloudPBX.API.Controllers;

[ApiController]
[Route("api/tenants/{tenantId:guid}/crm")]
[Authorize]
[Produces("application/json")]
public class CrmController : ControllerBase
{
    private readonly ICrmService _crmService;

    public CrmController(ICrmService crmService) => _crmService = crmService;

    [HttpGet("integrations")]
    public async Task<ActionResult<IEnumerable<CrmIntegrationDto>>> GetIntegrations(Guid tenantId, CancellationToken ct)
        => Ok(await _crmService.GetIntegrationsAsync(tenantId, ct));

    [HttpPost("integrations")]
    [Authorize(Roles = "SuperAdmin,ResellerAdmin,TenantAdmin")]
    public async Task<ActionResult<CrmIntegrationDto>> CreateIntegration(Guid tenantId, [FromBody] CreateCrmIntegrationRequest request, CancellationToken ct)
    {
        var integration = await _crmService.CreateIntegrationAsync(tenantId, request, ct);
        return Ok(integration);
    }

    [HttpDelete("integrations/{id:guid}")]
    [Authorize(Roles = "SuperAdmin,ResellerAdmin,TenantAdmin")]
    public async Task<IActionResult> DeleteIntegration(Guid tenantId, Guid id, CancellationToken ct)
    {
        await _crmService.DeleteIntegrationAsync(id, ct);
        return NoContent();
    }

    [HttpPost("integrations/{id:guid}/test")]
    public async Task<ActionResult<bool>> TestConnection(Guid tenantId, Guid id, CancellationToken ct)
    {
        var result = await _crmService.TestConnectionAsync(id, ct);
        return Ok(new { connected = result });
    }

    [HttpPost("lookup")]
    public async Task<ActionResult<CrmLookupResult>> LookupContact(Guid tenantId, [FromBody] string phoneNumber, CancellationToken ct)
    {
        var result = await _crmService.LookupContactAsync(new CrmLookupRequest(tenantId, phoneNumber), ct);
        return Ok(result);
    }

    [HttpPost("log-call")]
    public async Task<IActionResult> LogCall(Guid tenantId, [FromBody] CrmCallLogRequest request, CancellationToken ct)
    {
        await _crmService.LogCallAsync(tenantId, request, ct);
        return NoContent();
    }
}
