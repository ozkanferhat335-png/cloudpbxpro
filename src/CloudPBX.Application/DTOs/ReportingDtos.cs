namespace CloudPBX.Application.DTOs;

public record ReportFilterRequest(
    Guid TenantId,
    DateTime From,
    DateTime To,
    string? ExtensionNumber = null,
    string? QueueId = null,
    string? AgentId = null
);

public record CallSummaryReportDto(
    DateTime From,
    DateTime To,
    int TotalCalls,
    int AnsweredCalls,
    int MissedCalls,
    int AbandonedCalls,
    double AnswerRate,
    double AbandonRate,
    double AverageTalkTime,
    double AverageWaitTime,
    int TotalMinutes,
    decimal TotalCost,
    IEnumerable<DailyCallStatDto> DailyBreakdown,
    IEnumerable<HourlyCallStatDto> HourlyBreakdown
);

public record AgentPerformanceReportDto(
    Guid ExtensionId,
    string ExtensionNumber,
    string AgentName,
    int TotalCalls,
    int AnsweredCalls,
    int MissedCalls,
    double AnswerRate,
    int TotalTalkTime,
    double AverageTalkTime,
    int LoginTime,
    double Utilization
);

public record QueuePerformanceReportDto(
    Guid QueueId,
    string QueueName,
    int TotalCalls,
    int AnsweredCalls,
    int AbandonedCalls,
    double ServiceLevel,
    double AverageWaitTime,
    double AverageTalkTime,
    int MaxWaitTime,
    IEnumerable<AgentPerformanceReportDto> AgentStats
);

public record ExtensionUsageReportDto(
    Guid ExtensionId,
    string Number,
    string DisplayName,
    int InboundCalls,
    int OutboundCalls,
    int InternalCalls,
    int TotalCalls,
    int TotalMinutes,
    decimal TotalCost
);

public record CdrExportRequest(
    Guid TenantId,
    DateTime From,
    DateTime To,
    string Format = "csv"
);
