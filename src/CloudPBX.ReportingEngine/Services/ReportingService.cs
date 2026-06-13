using System.Text;
using CloudPBX.Application.DTOs;
using CloudPBX.Application.Interfaces;
using CloudPBX.Domain.Enums;
using CloudPBX.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace CloudPBX.ReportingEngine.Services;

public class ReportingService : IReportingService
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<ReportingService> _logger;

    public ReportingService(IUnitOfWork uow, ILogger<ReportingService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public async Task<CallSummaryReportDto> GetCallSummaryAsync(ReportFilterRequest filter, CancellationToken ct = default)
    {
        var records = (await _uow.CallRecords.GetByTenantAsync(filter.TenantId, filter.From, filter.To, ct)).ToList();

        var total = records.Count;
        var answered = records.Count(r => r.Status == CallStatus.Answered);
        var missed = records.Count(r => r.Status == CallStatus.NoAnswer);
        var abandoned = records.Count(r => r.Status == CallStatus.Cancelled);
        var answerRate = total > 0 ? (double)answered / total * 100 : 0;
        var abandonRate = total > 0 ? (double)abandoned / total * 100 : 0;
        var avgTalk = answered > 0 ? records.Where(r => r.Status == CallStatus.Answered).Average(r => r.Duration) : 0;
        var avgWait = records.Any(r => r.WaitTime > 0) ? records.Average(r => r.WaitTime) : 0;
        var totalMinutes = records.Sum(r => r.Duration) / 60;
        var totalCost = records.Sum(r => r.Cost);

        // Daily breakdown
        var dailyStats = await _uow.CallRecords.GetDailyStatsAsync(filter.TenantId, filter.From, filter.To, ct);
        var daily = dailyStats.Select(kvp => new DailyCallStatDto(kvp.Key, kvp.Value, 0, 0)).ToList();

        // Hourly breakdown
        var hourly = records
            .GroupBy(r => r.StartTime.Hour)
            .Select(g => new HourlyCallStatDto(g.Key, g.Count(), g.Count(r => r.Status == CallStatus.Answered)))
            .OrderBy(h => h.Hour)
            .ToList();

        return new CallSummaryReportDto(
            filter.From, filter.To, total, answered, missed, abandoned,
            Math.Round(answerRate, 2), Math.Round(abandonRate, 2),
            Math.Round(avgTalk, 2), Math.Round(avgWait, 2),
            totalMinutes, totalCost, daily, hourly
        );
    }

    public async Task<IEnumerable<AgentPerformanceReportDto>> GetAgentPerformanceAsync(ReportFilterRequest filter, CancellationToken ct = default)
    {
        var extensions = await _uow.Extensions.GetByTenantAsync(filter.TenantId, ct);
        var result = new List<AgentPerformanceReportDto>();

        foreach (var ext in extensions)
        {
            var records = (await _uow.CallRecords.GetByExtensionAsync(ext.Id, filter.From, filter.To, ct)).ToList();
            if (!records.Any()) continue;

            var answered = records.Count(r => r.Status == CallStatus.Answered);
            var missed = records.Count(r => r.Status == CallStatus.NoAnswer);
            var total = records.Count;
            var answerRate = total > 0 ? (double)answered / total * 100 : 0;
            var totalTalk = records.Sum(r => r.Duration);
            var avgTalk = answered > 0 ? records.Where(r => r.Status == CallStatus.Answered).Average(r => r.Duration) : 0;

            result.Add(new AgentPerformanceReportDto(
                ext.Id, ext.Number, ext.DisplayName,
                total, answered, missed,
                Math.Round(answerRate, 2), totalTalk, Math.Round(avgTalk, 2),
                0, 0
            ));
        }

        return result.OrderByDescending(r => r.TotalCalls);
    }

    public async Task<IEnumerable<QueuePerformanceReportDto>> GetQueuePerformanceAsync(ReportFilterRequest filter, CancellationToken ct = default)
    {
        var queues = await _uow.CallQueues.GetByTenantAsync(filter.TenantId, ct);
        var result = new List<QueuePerformanceReportDto>();

        foreach (var queue in queues)
        {
            var records = (await _uow.CallRecords.GetByTenantAsync(filter.TenantId, filter.From, filter.To, ct))
                .Where(r => r.QueueId == queue.Id.ToString())
                .ToList();

            var total = records.Count;
            var answered = records.Count(r => r.Status == CallStatus.Answered);
            var abandoned = records.Count(r => r.Status == CallStatus.Cancelled);
            var avgWait = records.Any() ? records.Average(r => r.WaitTime) : 0;
            var avgTalk = answered > 0 ? records.Where(r => r.Status == CallStatus.Answered).Average(r => r.Duration) : 0;
            var maxWait = records.Any() ? records.Max(r => r.WaitTime) : 0;
            var serviceLevel = total > 0 ? (double)answered / total * 100 : 0;

            result.Add(new QueuePerformanceReportDto(
                queue.Id, queue.Name, total, answered, abandoned,
                Math.Round(serviceLevel, 2), Math.Round(avgWait, 2),
                Math.Round(avgTalk, 2), maxWait,
                Enumerable.Empty<AgentPerformanceReportDto>()
            ));
        }

        return result;
    }

    public async Task<IEnumerable<ExtensionUsageReportDto>> GetExtensionUsageAsync(ReportFilterRequest filter, CancellationToken ct = default)
    {
        var extensions = await _uow.Extensions.GetByTenantAsync(filter.TenantId, ct);
        var result = new List<ExtensionUsageReportDto>();

        foreach (var ext in extensions)
        {
            var records = (await _uow.CallRecords.GetByExtensionAsync(ext.Id, filter.From, filter.To, ct)).ToList();
            if (!records.Any()) continue;

            result.Add(new ExtensionUsageReportDto(
                ext.Id, ext.Number, ext.DisplayName,
                records.Count(r => r.Direction == CallDirection.Inbound),
                records.Count(r => r.Direction == CallDirection.Outbound),
                records.Count(r => r.Direction == CallDirection.Internal),
                records.Count,
                records.Sum(r => r.Duration) / 60,
                records.Sum(r => r.Cost)
            ));
        }

        return result.OrderByDescending(r => r.TotalCalls);
    }

    public async Task<byte[]> ExportCdrAsync(CdrExportRequest request, CancellationToken ct = default)
    {
        var records = await _uow.CallRecords.GetByTenantAsync(request.TenantId, request.From, request.To, ct);

        if (request.Format.ToLower() == "csv")
        {
            var sb = new StringBuilder();
            sb.AppendLine("CallId,CallerNumber,CalledNumber,Direction,Status,StartTime,EndTime,Duration,Cost,Recorded");

            foreach (var r in records)
            {
                sb.AppendLine($"{r.CallId},{r.CallerNumber},{r.CalledNumber},{r.Direction},{r.Status}," +
                    $"{r.StartTime:yyyy-MM-dd HH:mm:ss},{r.EndTime:yyyy-MM-dd HH:mm:ss}," +
                    $"{r.Duration},{r.Cost},{r.Recorded}");
            }

            return Encoding.UTF8.GetBytes(sb.ToString());
        }

        throw new NotSupportedException($"Export format '{request.Format}' is not supported.");
    }
}
