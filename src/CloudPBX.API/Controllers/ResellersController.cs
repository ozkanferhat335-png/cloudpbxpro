using CloudPBX.Application.DTOs;
using CloudPBX.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloudPBX.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "SuperAdmin,ResellerAdmin")]
[Produces("application/json")]
public class ResellersController : ControllerBase
{
    private readonly IResellerService _resellerService;

    public ResellersController(IResellerService resellerService) => _resellerService = resellerService;

    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<ActionResult<IEnumerable<ResellerDto>>> GetAll(CancellationToken ct)
        => Ok(await _resellerService.GetAllAsync(ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ResellerDto>> GetById(Guid id, CancellationToken ct)
    {
        try { return Ok(await _resellerService.GetByIdAsync(id, ct)); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<ActionResult<ResellerDto>> Create([FromBody] CreateResellerRequest request, CancellationToken ct)
    {
        var reseller = await _resellerService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = reseller.Id }, reseller);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ResellerDto>> Update(Guid id, [FromBody] UpdateResellerRequest request, CancellationToken ct)
    {
        try { return Ok(await _resellerService.UpdateAsync(id, request, ct)); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPost("{id:guid}/suspend")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Suspend(Guid id, CancellationToken ct)
    {
        try { await _resellerService.SuspendAsync(id, ct); return NoContent(); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPost("{id:guid}/activate")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Activate(Guid id, CancellationToken ct)
    {
        try { await _resellerService.ActivateAsync(id, ct); return NoContent(); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        try { await _resellerService.DeleteAsync(id, ct); return NoContent(); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPost("{id:guid}/regenerate-api-key")]
    public async Task<ActionResult<string>> RegenerateApiKey(Guid id, CancellationToken ct)
    {
        try
        {
            var key = await _resellerService.RegenerateApiKeyAsync(id, ct);
            return Ok(new { apiKey = key });
        }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpGet("{id:guid}/stats")]
    public async Task<ActionResult<ResellerStatsDto>> GetStats(Guid id, CancellationToken ct)
    {
        try { return Ok(await _resellerService.GetStatsAsync(id, ct)); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPut("{id:guid}/white-label")]
    public async Task<IActionResult> SetWhiteLabel(Guid id, [FromBody] SetWhiteLabelRequest request, CancellationToken ct)
    {
        try { await _resellerService.SetWhiteLabelAsync(id, request.Enabled, request.Domain, ct); return NoContent(); }
        catch (KeyNotFoundException) { return NotFound(); }
    }
}

public record SetWhiteLabelRequest(bool Enabled, string? Domain);
