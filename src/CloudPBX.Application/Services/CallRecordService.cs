using CloudPBX.Application.DTOs;
using CloudPBX.Application.Interfaces;
using CloudPBX.Domain.Entities;
using CloudPBX.Domain.Enums;
using CloudPBX.Domain.Interfaces;

namespace CloudPBX.Application.Services;

public class CallRecordService : ICallRecordService
{
    private readonly IUnitOfWork _uow;
    private readonly IActiveCalls _activeCalls;

    public CallRecordService(IUnitOfWork uow, IActiveCalls activeCalls)
    {
        _uow = uow;
        _activeCalls = activeCalls;
    }

    public async Task<CallRecordDto?> GetByCallIdAsync(string callId, CancellationToken ct = default)
    {
        var record = await _uow.CallRecords.GetByCallIdAsync(callId, ct);
        return record is null ? null : MapToDto(record);
    }

    public async Task<CallRecordPagedDto> GetPagedAsync(Guid tenantId, int page, int pageSize, CancellationToken ct = default)
    {
        var records = await _uow.CallRecords.GetPagedAsync(tenantId, page, pageSize, ct);
        var total = await _uow.CallRecords.CountAsync(r => r.TenantId == tenantId, ct);
        return new CallRecordPagedDto(records.Select(MapToDto), total, page, pageSize);
    }

    public async Task<IEnumerable<CallRecordDto>> GetByTenantAsync(Guid tenantId, DateTime from, DateTime to, CancellationToken ct = default)
    {
        var records = await _uow.CallRecords.GetByTenantAsync(tenantId, from, to, ct);
        return records.Select(MapToDto);
    }

    public async Task<IEnumerable<CallRecordDto>> GetByExtensionAsync(Guid extensionId, DateTime from, DateTime to, CancellationToken ct = default)
    {
        var records = await _uow.CallRecords.GetByExtensionAsync(extensionId, from, to, ct);
        return records.Select(MapToDto);
    }

    public async Task<CallStatsDto> GetStatsAsync(Guid tenantId, DateTime from, DateTime to, CancellationToken ct = default)
    {
        var records = await _uow.CallRecords.GetByTenantAsync(tenantId, from, to, ct);
        var list = records.ToList();

        var answered = list.Count(r => r.Status == CallStatus.Answered);
        var missed = list.Count(r => r.Status == CallStatus.NoAnswer);
        var inbound = list.Count(r => r.Direction == CallDirection.Inbound);
        var outbound = list.Count(r => r.Direction == CallDirection.Outbound);
        var internal_ = list.Count(r => r.Direction == CallDirection.Internal);
        var total = list.Count;
        var answerRate = total > 0 ? (double)answered / total * 100 : 0;
        var avgDuration = answered > 0 ? list.Where(r => r.Status == CallStatus.Answered).Average(r => r.Duration) : 0;
        var totalMinutes = list.Sum(r => r.Duration) / 60;

        return new CallStatsDto(total, answered, missed, inbound, outbound, internal_,
            Math.Round(answerRate, 2), Math.Round(avgDuration, 2), totalMinutes);
    }

    public async Task<IEnumerable<DailyCallStatDto>> GetDailyStatsAsync(Guid tenantId, DateTime from, DateTime to, CancellationToken ct = default)
    {
        var stats = await _uow.CallRecords.GetDailyStatsAsync(tenantId, from, to, ct);
        return stats.Select(kvp => new DailyCallStatDto(kvp.Key, kvp.Value, 0, 0));
    }

    public async Task<IEnumerable<ActiveCallDto>> GetActiveCallsAsync(Guid tenantId, CancellationToken ct = default)
    {
        return await _activeCalls.GetActiveCallsAsync(tenantId, ct);
    }

    public async Task<string> GetRecordingUrlAsync(Guid callRecordId, CancellationToken ct = default)
    {
        var record = await _uow.CallRecords.GetByIdAsync(callRecordId, ct)
            ?? throw new KeyNotFoundException($"Call record {callRecordId} not found.");
        if (!record.Recorded || string.IsNullOrEmpty(record.RecordingUrl))
            throw new InvalidOperationException("No recording available for this call.");
        return record.RecordingUrl;
    }

    public async Task SetNotesAsync(Guid callRecordId, string notes, CancellationToken ct = default)
    {
        var record = await _uow.CallRecords.GetByIdAsync(callRecordId, ct)
            ?? throw new KeyNotFoundException($"Call record {callRecordId} not found.");
        record.SetNotes(notes);
        _uow.CallRecords.Update(record);
        await _uow.SaveChangesAsync(ct);
    }

    private static CallRecordDto MapToDto(CallRecord r) => new(
        r.Id, r.TenantId, r.CallId, r.CallerNumber, r.CallerName,
        r.CalledNumber, r.CalledName, r.Direction, r.Status,
        r.StartTime, r.AnswerTime, r.EndTime, r.Duration, r.BillableDuration,
        r.HangupCause, r.RecordingUrl, r.Recorded, r.AiSummary,
        r.SentimentScore, r.Notes, r.Cost, r.IsTransferred, r.TransferredTo,
        r.WaitTime, r.QueueId, r.AgentId, r.DidNumber
    );
}
