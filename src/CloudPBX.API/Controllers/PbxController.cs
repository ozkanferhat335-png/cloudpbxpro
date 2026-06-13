using CloudPBX.Application.DTOs;
using CloudPBX.PbxEngine.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloudPBX.API.Controllers;

[ApiController]
[Route("api/tenants/{tenantId:guid}")]
[Authorize]
[Produces("application/json")]
public class PbxController : ControllerBase
{
    private readonly PbxService _pbxService;

    public PbxController(PbxService pbxService) => _pbxService = pbxService;

    // ─── IVR Menus ───────────────────────────────────────────────────────────

    [HttpGet("ivr-menus")]
    public async Task<ActionResult<IEnumerable<IvrMenuDto>>> GetIvrMenus(Guid tenantId, CancellationToken ct)
        => Ok(await _pbxService.GetIvrMenusByTenantAsync(tenantId, ct));

    [HttpGet("ivr-menus/{id:guid}")]
    public async Task<ActionResult<IvrMenuDto>> GetIvrMenu(Guid tenantId, Guid id, CancellationToken ct)
    {
        try { return Ok(await _pbxService.GetIvrMenuAsync(id, ct)); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPost("ivr-menus")]
    [Authorize(Roles = "SuperAdmin,ResellerAdmin,TenantAdmin")]
    public async Task<ActionResult<IvrMenuDto>> CreateIvrMenu(Guid tenantId, [FromBody] CreateIvrMenuRequest request, CancellationToken ct)
    {
        var menu = await _pbxService.CreateIvrMenuAsync(tenantId, request, ct);
        return CreatedAtAction(nameof(GetIvrMenu), new { tenantId, id = menu.Id }, menu);
    }

    [HttpPut("ivr-menus/{id:guid}")]
    public async Task<ActionResult<IvrMenuDto>> UpdateIvrMenu(Guid tenantId, Guid id, [FromBody] UpdateIvrMenuRequest request, CancellationToken ct)
    {
        try { return Ok(await _pbxService.UpdateIvrMenuAsync(id, request, ct)); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpDelete("ivr-menus/{id:guid}")]
    [Authorize(Roles = "SuperAdmin,ResellerAdmin,TenantAdmin")]
    public async Task<IActionResult> DeleteIvrMenu(Guid tenantId, Guid id, CancellationToken ct)
    {
        try { await _pbxService.DeleteIvrMenuAsync(id, ct); return NoContent(); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    // ─── Ring Groups ─────────────────────────────────────────────────────────

    [HttpGet("ring-groups")]
    public async Task<ActionResult<IEnumerable<RingGroupDto>>> GetRingGroups(Guid tenantId, CancellationToken ct)
        => Ok(await _pbxService.GetRingGroupsByTenantAsync(tenantId, ct));

    [HttpGet("ring-groups/{id:guid}")]
    public async Task<ActionResult<RingGroupDto>> GetRingGroup(Guid tenantId, Guid id, CancellationToken ct)
    {
        try { return Ok(await _pbxService.GetRingGroupAsync(id, ct)); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPost("ring-groups")]
    [Authorize(Roles = "SuperAdmin,ResellerAdmin,TenantAdmin")]
    public async Task<ActionResult<RingGroupDto>> CreateRingGroup(Guid tenantId, [FromBody] CreateRingGroupRequest request, CancellationToken ct)
    {
        try
        {
            var group = await _pbxService.CreateRingGroupAsync(tenantId, request, ct);
            return CreatedAtAction(nameof(GetRingGroup), new { tenantId, id = group.Id }, group);
        }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpPut("ring-groups/{id:guid}")]
    public async Task<ActionResult<RingGroupDto>> UpdateRingGroup(Guid tenantId, Guid id, [FromBody] UpdateRingGroupRequest request, CancellationToken ct)
    {
        try { return Ok(await _pbxService.UpdateRingGroupAsync(id, request, ct)); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpDelete("ring-groups/{id:guid}")]
    [Authorize(Roles = "SuperAdmin,ResellerAdmin,TenantAdmin")]
    public async Task<IActionResult> DeleteRingGroup(Guid tenantId, Guid id, CancellationToken ct)
    {
        try { await _pbxService.DeleteRingGroupAsync(id, ct); return NoContent(); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    // ─── Call Queues ─────────────────────────────────────────────────────────

    [HttpGet("queues")]
    public async Task<ActionResult<IEnumerable<CallQueueDto>>> GetQueues(Guid tenantId, CancellationToken ct)
        => Ok(await _pbxService.GetQueuesByTenantAsync(tenantId, ct));

    [HttpGet("queues/{id:guid}")]
    public async Task<ActionResult<CallQueueDto>> GetQueue(Guid tenantId, Guid id, CancellationToken ct)
    {
        try { return Ok(await _pbxService.GetQueueAsync(id, ct)); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPost("queues")]
    [Authorize(Roles = "SuperAdmin,ResellerAdmin,TenantAdmin")]
    public async Task<ActionResult<CallQueueDto>> CreateQueue(Guid tenantId, [FromBody] CreateCallQueueRequest request, CancellationToken ct)
    {
        try
        {
            var queue = await _pbxService.CreateQueueAsync(tenantId, request, ct);
            return CreatedAtAction(nameof(GetQueue), new { tenantId, id = queue.Id }, queue);
        }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpPut("queues/{id:guid}")]
    public async Task<ActionResult<CallQueueDto>> UpdateQueue(Guid tenantId, Guid id, [FromBody] UpdateCallQueueRequest request, CancellationToken ct)
    {
        try { return Ok(await _pbxService.UpdateQueueAsync(id, request, ct)); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpDelete("queues/{id:guid}")]
    [Authorize(Roles = "SuperAdmin,ResellerAdmin,TenantAdmin")]
    public async Task<IActionResult> DeleteQueue(Guid tenantId, Guid id, CancellationToken ct)
    {
        try { await _pbxService.DeleteQueueAsync(id, ct); return NoContent(); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    // ─── DIDs ─────────────────────────────────────────────────────────────────

    [HttpGet("dids")]
    public async Task<ActionResult<IEnumerable<DidDto>>> GetDids(Guid tenantId, CancellationToken ct)
        => Ok(await _pbxService.GetDidsByTenantAsync(tenantId, ct));

    [HttpGet("dids/{id:guid}")]
    public async Task<ActionResult<DidDto>> GetDid(Guid tenantId, Guid id, CancellationToken ct)
    {
        try { return Ok(await _pbxService.GetDidAsync(id, ct)); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPost("dids")]
    [Authorize(Roles = "SuperAdmin,ResellerAdmin,TenantAdmin")]
    public async Task<ActionResult<DidDto>> CreateDid(Guid tenantId, [FromBody] CreateDidRequest request, CancellationToken ct)
    {
        try
        {
            var did = await _pbxService.CreateDidAsync(tenantId, request, ct);
            return CreatedAtAction(nameof(GetDid), new { tenantId, id = did.Id }, did);
        }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpPut("dids/{id:guid}/destination")]
    public async Task<IActionResult> SetDidDestination(Guid tenantId, Guid id, [FromBody] SetDidDestinationRequest request, CancellationToken ct)
    {
        try { await _pbxService.SetDidDestinationAsync(id, request, ct); return NoContent(); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpDelete("dids/{id:guid}")]
    [Authorize(Roles = "SuperAdmin,ResellerAdmin,TenantAdmin")]
    public async Task<IActionResult> DeleteDid(Guid tenantId, Guid id, CancellationToken ct)
    {
        try { await _pbxService.DeleteDidAsync(id, ct); return NoContent(); }
        catch (KeyNotFoundException) { return NotFound(); }
    }
}
