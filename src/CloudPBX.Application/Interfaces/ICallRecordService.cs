using CloudPBX.Application.DTOs;

namespace CloudPBX.Application.Interfaces;

public interface ICallRecordService
{
    Task<CallRecordDto?> GetByCallIdAsync(string callId, CancellationToken ct = default);
    Task<CallRecordPagedDto> GetPagedAsync(Guid tenantId, int page, int pageSize, CancellationToken ct = default);
    Task<IEnumerable<CallRecordDto>> GetByTenantAsync(Guid tenantId, DateTime from, DateTime to, CancellationToken ct = default);
    Task<IEnumerable<CallRecordDto>> GetByExtensionAsync(Guid extensionId, DateTime from, DateTime to, CancellationToken ct = default);
    Task<CallStatsDto> GetStatsAsync(Guid tenantId, DateTime from, DateTime to, CancellationToken ct = default);
    Task<IEnumerable<DailyCallStatDto>> GetDailyStatsAsync(Guid tenantId, DateTime from, DateTime to, CancellationToken ct = default);
    Task<IEnumerable<ActiveCallDto>> GetActiveCallsAsync(Guid tenantId, CancellationToken ct = default);
    Task<string> GetRecordingUrlAsync(Guid callRecordId, CancellationToken ct = default);
    Task SetNotesAsync(Guid callRecordId, string notes, CancellationToken ct = default);
}
