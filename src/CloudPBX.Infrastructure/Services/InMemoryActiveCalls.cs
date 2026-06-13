using CloudPBX.Application.DTOs;
using CloudPBX.Application.Interfaces;
using System.Collections.Concurrent;

namespace CloudPBX.Infrastructure.Services;

public class InMemoryActiveCalls : IActiveCalls
{
    private readonly ConcurrentDictionary<string, ActiveCallDto> _calls = new();

    public Task<IEnumerable<ActiveCallDto>> GetActiveCallsAsync(Guid tenantId, CancellationToken ct = default)
    {
        var calls = _calls.Values.Where(c => c.TenantId == tenantId);
        return Task.FromResult(calls);
    }

    public Task AddCallAsync(ActiveCallDto call, CancellationToken ct = default)
    {
        _calls[call.CallId] = call;
        return Task.CompletedTask;
    }

    public Task RemoveCallAsync(string callId, CancellationToken ct = default)
    {
        _calls.TryRemove(callId, out _);
        return Task.CompletedTask;
    }

    public Task UpdateCallStatusAsync(string callId, string status, CancellationToken ct = default)
    {
        if (_calls.TryGetValue(callId, out var call))
        {
            // Replace with updated status (records are immutable, so recreate)
            _calls[callId] = call with { Status = Enum.Parse<Domain.Enums.CallStatus>(status) };
        }
        return Task.CompletedTask;
    }

    public Task<int> GetActiveCountAsync(Guid tenantId, CancellationToken ct = default)
    {
        var count = _calls.Values.Count(c => c.TenantId == tenantId);
        return Task.FromResult(count);
    }
}
