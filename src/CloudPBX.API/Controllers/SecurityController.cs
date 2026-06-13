using CloudPBX.Application.DTOs;
using CloudPBX.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloudPBX.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "SuperAdmin,ResellerAdmin,TenantAdmin")]
[Produces("application/json")]
public class SecurityController : ControllerBase
{
    private readonly ISecurityService _securityService;

    public SecurityController(ISecurityService securityService) => _securityService = securityService;

    [HttpGet("dashboard")]
    public async Task<ActionResult<SecurityDashboardDto>> GetDashboard(CancellationToken ct)
        => Ok(await _securityService.GetDashboardAsync(ct));

    [HttpGet("blacklist")]
    public async Task<ActionResult<IEnumerable<IpBlacklistDto>>> GetBlacklist(CancellationToken ct)
        => Ok(await _securityService.GetBlacklistAsync(ct));

    [HttpPost("blacklist")]
    public async Task<ActionResult<IpBlacklistDto>> AddToBlacklist([FromBody] AddIpBlacklistRequest request, CancellationToken ct)
    {
        var entry = await _securityService.AddToBlacklistAsync(request, ct);
        return Ok(entry);
    }

    [HttpDelete("blacklist/{id:guid}")]
    public async Task<IActionResult> RemoveFromBlacklist(Guid id, CancellationToken ct)
    {
        try { await _securityService.RemoveFromBlacklistAsync(id, ct); return NoContent(); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpGet("geo-blocks")]
    public async Task<ActionResult<IEnumerable<GeoBlockDto>>> GetGeoBlocks(CancellationToken ct)
        => Ok(await _securityService.GetGeoBlocksAsync(ct));

    [HttpPost("geo-blocks")]
    public async Task<ActionResult<GeoBlockDto>> AddGeoBlock([FromBody] AddGeoBlockRequest request, CancellationToken ct)
        => Ok(await _securityService.AddGeoBlockAsync(request, ct));

    [HttpDelete("geo-blocks/{id:guid}")]
    public async Task<IActionResult> RemoveGeoBlock(Guid id, CancellationToken ct)
    {
        await _securityService.RemoveGeoBlockAsync(id, ct);
        return NoContent();
    }

    [HttpGet("events")]
    public async Task<ActionResult<IEnumerable<SecurityEventDto>>> GetRecentEvents([FromQuery] int count = 50, CancellationToken ct = default)
        => Ok(await _securityService.GetRecentEventsAsync(count, ct));

    [HttpGet("check-ip/{ip}")]
    public async Task<ActionResult<bool>> CheckIp(string ip, CancellationToken ct)
        => Ok(new { ip, isBlocked = await _securityService.IsIpBlockedAsync(ip, ct) });
}
