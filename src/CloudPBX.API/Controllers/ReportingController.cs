using CloudPBX.Application.DTOs;
using CloudPBX.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloudPBX.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class ReportingController : ControllerBase
{
    private readonly IReportingService _reportingService;

    public ReportingController(IReportingService reportingService) => _reportingService = reportingService;

    [HttpPost("call-summary")]
    public async Task<ActionResult<CallSummaryReportDto>> GetCallSummary([FromBody] ReportFilterRequest filter, CancellationToken ct)
        => Ok(await _reportingService.GetCallSummaryAsync(filter, ct));

    [HttpPost("agent-performance")]
    public async Task<ActionResult<IEnumerable<AgentPerformanceReportDto>>> GetAgentPerformance([FromBody] ReportFilterRequest filter, CancellationToken ct)
        => Ok(await _reportingService.GetAgentPerformanceAsync(filter, ct));

    [HttpPost("queue-performance")]
    public async Task<ActionResult<IEnumerable<QueuePerformanceReportDto>>> GetQueuePerformance([FromBody] ReportFilterRequest filter, CancellationToken ct)
        => Ok(await _reportingService.GetQueuePerformanceAsync(filter, ct));

    [HttpPost("extension-usage")]
    public async Task<ActionResult<IEnumerable<ExtensionUsageReportDto>>> GetExtensionUsage([FromBody] ReportFilterRequest filter, CancellationToken ct)
        => Ok(await _reportingService.GetExtensionUsageAsync(filter, ct));

    [HttpPost("export-cdr")]
    public async Task<IActionResult> ExportCdr([FromBody] CdrExportRequest request, CancellationToken ct)
    {
        try
        {
            var data = await _reportingService.ExportCdrAsync(request, ct);
            var contentType = request.Format.ToLower() == "csv" ? "text/csv" : "application/octet-stream";
            var fileName = $"cdr_{request.TenantId}_{request.From:yyyyMMdd}_{request.To:yyyyMMdd}.{request.Format}";
            return File(data, contentType, fileName);
        }
        catch (NotSupportedException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
