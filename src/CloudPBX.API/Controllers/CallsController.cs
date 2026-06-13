using CloudPBX.Application.DTOs;
using CloudPBX.Application.Interfaces;
using CloudPBX.PbxEngine.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// Alias to avoid conflict with PbxEngine.Interfaces.CallResult
using ApiCallResult = CloudPBX.PbxEngine.Interfaces.CallResult;

namespace CloudPBX.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class CallsController : ControllerBase
{
    private readonly ICallRecordService _callRecordService;
    private readonly IPbxCallManager _pbxCallManager;

    public CallsController(ICallRecordService callRecordService, IPbxCallManager pbxCallManager)
    {
        _callRecordService = callRecordService;
        _pbxCallManager = pbxCallManager;
    }

    [HttpGet]
    public async Task<ActionResult<CallRecordPagedDto>> GetPaged(
        [FromQuery] Guid tenantId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken ct = default)
        => Ok(await _callRecordService.GetPagedAsync(tenantId, page, pageSize, ct));

    [HttpGet("{callId}")]
    public async Task<ActionResult<CallRecordDto>> GetByCallId(string callId, CancellationToken ct)
    {
        var record = await _callRecordService.GetByCallIdAsync(callId, ct);
        return record is null ? NotFound() : Ok(record);
    }

    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<ActiveCallDto>>> GetActive([FromQuery] Guid tenantId, CancellationToken ct)
        => Ok(await _callRecordService.GetActiveCallsAsync(tenantId, ct));

    [HttpGet("stats")]
    public async Task<ActionResult<CallStatsDto>> GetStats(
        [FromQuery] Guid tenantId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken ct)
    {
        var fromDate = from ?? DateTime.UtcNow.Date;
        var toDate = to ?? DateTime.UtcNow;
        return Ok(await _callRecordService.GetStatsAsync(tenantId, fromDate, toDate, ct));
    }

    [HttpGet("daily-stats")]
    public async Task<ActionResult<IEnumerable<DailyCallStatDto>>> GetDailyStats(
        [FromQuery] Guid tenantId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken ct)
    {
        var fromDate = from ?? DateTime.UtcNow.AddDays(-30);
        var toDate = to ?? DateTime.UtcNow;
        return Ok(await _callRecordService.GetDailyStatsAsync(tenantId, fromDate, toDate, ct));
    }

    [HttpPost("initiate")]
    public async Task<ActionResult<CallResult>> Initiate([FromBody] InitiateCallRequest request, CancellationToken ct)
    {
        var result = await _pbxCallManager.InitiateCallAsync(request.TenantId, request.FromExtension, request.ToNumber, ct);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("{callId}/transfer")]
    public async Task<ActionResult<CallResult>> Transfer(string callId, [FromBody] TransferCallRequest request, CancellationToken ct)
    {
        var result = await _pbxCallManager.TransferCallAsync(callId, request.TargetExtension, request.Attended, ct);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("{callId}/park")]
    public async Task<ActionResult<CallResult>> Park(string callId, [FromBody] ParkCallRequest request, CancellationToken ct)
    {
        var userId = User.FindFirst("sub")?.Value ?? "unknown";
        var result = await _pbxCallManager.ParkCallAsync(callId, request.ParkSlot, userId, ct);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("pickup-parked/{parkSlot}")]
    public async Task<ActionResult<CallResult>> PickupParked(string parkSlot, [FromQuery] Guid tenantId, CancellationToken ct)
    {
        var userId = User.FindFirst("sub")?.Value ?? "unknown";
        var result = await _pbxCallManager.PickupParkedCallAsync(parkSlot, tenantId, userId, ct);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("{callId}/hold")]
    public async Task<ActionResult<CallResult>> Hold(string callId, CancellationToken ct)
    {
        var result = await _pbxCallManager.HoldCallAsync(callId, ct);
        return Ok(result);
    }

    [HttpPost("{callId}/unhold")]
    public async Task<ActionResult<CallResult>> Unhold(string callId, CancellationToken ct)
    {
        var result = await _pbxCallManager.UnholdCallAsync(callId, ct);
        return Ok(result);
    }

    [HttpPost("{callId}/hangup")]
    public async Task<ActionResult<CallResult>> Hangup(string callId, CancellationToken ct)
    {
        var result = await _pbxCallManager.HangupCallAsync(callId, ct: ct);
        return Ok(result);
    }

    [HttpGet("parked")]
    public async Task<ActionResult<IEnumerable<object>>> GetParked([FromQuery] Guid tenantId, CancellationToken ct)
    {
        var parked = await _pbxCallManager.GetParkedCallsAsync(tenantId, ct);
        return Ok(parked);
    }

    [HttpGet("{callRecordId:guid}/recording")]
    public async Task<ActionResult<string>> GetRecording(Guid callRecordId, CancellationToken ct)
    {
        try
        {
            var url = await _callRecordService.GetRecordingUrlAsync(callRecordId, ct);
            return Ok(new { url });
        }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPut("{callRecordId:guid}/notes")]
    public async Task<IActionResult> SetNotes(Guid callRecordId, [FromBody] SetNotesRequest request, CancellationToken ct)
    {
        try { await _callRecordService.SetNotesAsync(callRecordId, request.Notes, ct); return NoContent(); }
        catch (KeyNotFoundException) { return NotFound(); }
    }
}

public record SetNotesRequest(string Notes);
