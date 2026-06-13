using CloudPBX.Application.DTOs;

namespace CloudPBX.Application.Interfaces;

public interface IReportingService
{
    Task<CallSummaryReportDto> GetCallSummaryAsync(ReportFilterRequest filter, CancellationToken ct = default);
    Task<IEnumerable<AgentPerformanceReportDto>> GetAgentPerformanceAsync(ReportFilterRequest filter, CancellationToken ct = default);
    Task<IEnumerable<QueuePerformanceReportDto>> GetQueuePerformanceAsync(ReportFilterRequest filter, CancellationToken ct = default);
    Task<IEnumerable<ExtensionUsageReportDto>> GetExtensionUsageAsync(ReportFilterRequest filter, CancellationToken ct = default);
    Task<byte[]> ExportCdrAsync(CdrExportRequest request, CancellationToken ct = default);
}
