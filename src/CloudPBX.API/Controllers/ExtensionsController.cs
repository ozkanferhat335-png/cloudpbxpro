using CloudPBX.Application.DTOs;
using CloudPBX.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloudPBX.API.Controllers;

[ApiController]
[Route("api/tenants/{tenantId:guid}/extensions")]
[Authorize]
[Produces("application/json")]
public class ExtensionsController : ControllerBase
{
    private readonly IExtensionService _extensionService;

    public ExtensionsController(IExtensionService extensionService) => _extensionService = extensionService;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ExtensionDto>>> GetAll(Guid tenantId, CancellationToken ct)
        => Ok(await _extensionService.GetByTenantAsync(tenantId, ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ExtensionDto>> GetById(Guid tenantId, Guid id, CancellationToken ct)
    {
        try { return Ok(await _extensionService.GetByIdAsync(id, ct)); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpGet("by-number/{number}")]
    public async Task<ActionResult<ExtensionDto>> GetByNumber(Guid tenantId, string number, CancellationToken ct)
    {
        try { return Ok(await _extensionService.GetByNumberAsync(tenantId, number, ct)); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,ResellerAdmin,TenantAdmin")]
    public async Task<ActionResult<ExtensionDto>> Create(Guid tenantId, [FromBody] CreateExtensionRequest request, CancellationToken ct)
    {
        try
        {
            var ext = await _extensionService.CreateAsync(tenantId, request, ct);
            return CreatedAtAction(nameof(GetById), new { tenantId, id = ext.Id }, ext);
        }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ExtensionDto>> Update(Guid tenantId, Guid id, [FromBody] UpdateExtensionRequest request, CancellationToken ct)
    {
        try { return Ok(await _extensionService.UpdateAsync(id, request, ct)); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "SuperAdmin,ResellerAdmin,TenantAdmin")]
    public async Task<IActionResult> Delete(Guid tenantId, Guid id, CancellationToken ct)
    {
        try { await _extensionService.DeleteAsync(id, ct); return NoContent(); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPost("{id:guid}/suspend")]
    public async Task<IActionResult> Suspend(Guid tenantId, Guid id, CancellationToken ct)
    {
        try { await _extensionService.SuspendAsync(id, ct); return NoContent(); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPost("{id:guid}/activate")]
    public async Task<IActionResult> Activate(Guid tenantId, Guid id, CancellationToken ct)
    {
        try { await _extensionService.ActivateAsync(id, ct); return NoContent(); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPut("{id:guid}/call-forward")]
    public async Task<IActionResult> SetCallForward(Guid tenantId, Guid id, [FromBody] SetCallForwardRequest request, CancellationToken ct)
    {
        try { await _extensionService.SetCallForwardAsync(id, request, ct); return NoContent(); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPut("{id:guid}/dnd")]
    public async Task<IActionResult> SetDnd(Guid tenantId, Guid id, [FromBody] SetDndRequest request, CancellationToken ct)
    {
        try { await _extensionService.SetDoNotDisturbAsync(id, request.Enabled, ct); return NoContent(); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPut("{id:guid}/voicemail")]
    public async Task<IActionResult> SetVoicemail(Guid tenantId, Guid id, [FromBody] SetVoicemailRequest request, CancellationToken ct)
    {
        try { await _extensionService.SetVoicemailAsync(id, request, ct); return NoContent(); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPut("{id:guid}/recording")]
    public async Task<IActionResult> SetRecording(Guid tenantId, Guid id, [FromBody] SetRecordingRequest request, CancellationToken ct)
    {
        try { await _extensionService.SetRecordingAsync(id, request.Enabled, ct); return NoContent(); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPut("{id:guid}/password")]
    public async Task<IActionResult> ChangePassword(Guid tenantId, Guid id, [FromBody] ChangeExtensionPasswordRequest request, CancellationToken ct)
    {
        try { await _extensionService.ChangePasswordAsync(id, request.NewPassword, ct); return NoContent(); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpGet("{id:guid}/registrations")]
    public async Task<ActionResult<IEnumerable<ExtensionRegistrationDto>>> GetRegistrations(Guid tenantId, Guid id, CancellationToken ct)
        => Ok(await _extensionService.GetRegistrationsAsync(id, ct));
}

public record SetDndRequest(bool Enabled);
public record SetRecordingRequest(bool Enabled);
public record ChangeExtensionPasswordRequest(string NewPassword);
