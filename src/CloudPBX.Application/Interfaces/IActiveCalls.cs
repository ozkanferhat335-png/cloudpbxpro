using CloudPBX.Application.DTOs;

namespace CloudPBX.Application.Interfaces;

public interface IActiveCalls
{
    Task<IEnumerable<ActiveCallDto>> GetActiveCallsAsync(Guid tenantId, CancellationToken ct = default);
    Task AddCallAsync(ActiveCallDto call, CancellationToken ct = default);
    Task RemoveCallAsync(string callId, CancellationToken ct = default);
    Task UpdateCallStatusAsync(string callId, string status, CancellationToken ct = default);
    Task<int> GetActiveCountAsync(Guid tenantId, CancellationToken ct = default);
}
