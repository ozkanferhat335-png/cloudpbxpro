using CloudPBX.Domain.Enums;

namespace CloudPBX.Application.DTOs;

public record CallRecordDto(
    Guid Id,
    Guid TenantId,
    string CallId,
    string CallerNumber,
    string? CallerName,
    string CalledNumber,
    string? CalledName,
    CallDirection Direction,
    CallStatus Status,
    DateTime StartTime,
    DateTime? AnswerTime,
    DateTime? EndTime,
    int Duration,
    int BillableDuration,
    string? HangupCause,
    string? RecordingUrl,
    bool Recorded,
    string? AiSummary,
    string? SentimentScore,
    string? Notes,
    decimal Cost,
    bool IsTransferred,
    string? TransferredTo,
    int WaitTime,
    string? QueueId,
    string? AgentId,
    string? DidNumber
);

public record CallRecordPagedDto(
    IEnumerable<CallRecordDto> Items,
    int TotalCount,
    int Page,
    int PageSize
);

public record ActiveCallDto(
    string CallId,
    Guid TenantId,
    string CallerNumber,
    string CalledNumber,
    CallDirection Direction,
    CallStatus Status,
    DateTime StartTime,
    int DurationSeconds
);

public record CallStatsDto(
    int TotalCalls,
    int AnsweredCalls,
    int MissedCalls,
    int InboundCalls,
    int OutboundCalls,
    int InternalCalls,
    double AnswerRate,
    double AverageDuration,
    int TotalMinutes
);

public record DailyCallStatDto(
    string Date,
    int Total,
    int Answered,
    int Missed
);

public record HourlyCallStatDto(
    int Hour,
    int Total,
    int Answered
);

public record InitiateCallRequest(
    string FromExtension,
    string ToNumber,
    Guid TenantId
);

public record TransferCallRequest(
    string CallId,
    string TargetExtension,
    bool Attended = false
);

public record ParkCallRequest(
    string CallId,
    string ParkSlot
);
