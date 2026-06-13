using CloudPBX.PbxEngine.Models;

namespace CloudPBX.PbxEngine.Interfaces;

public interface IPbxCallManager
{
    Task<CallResult> InitiateCallAsync(Guid tenantId, string fromExtension, string toNumber, CancellationToken ct = default);
    Task<CallResult> TransferCallAsync(string callId, string targetExtension, bool attended, CancellationToken ct = default);
    Task<CallResult> ParkCallAsync(string callId, string parkSlot, string parkedBy, CancellationToken ct = default);
    Task<CallResult> PickupParkedCallAsync(string parkSlot, Guid tenantId, string pickupBy, CancellationToken ct = default);
    Task<CallResult> PickupCallAsync(string targetExtension, Guid tenantId, string pickupBy, CancellationToken ct = default);
    Task<CallResult> HoldCallAsync(string callId, CancellationToken ct = default);
    Task<CallResult> UnholdCallAsync(string callId, CancellationToken ct = default);
    Task<CallResult> HangupCallAsync(string callId, string? cause = null, CancellationToken ct = default);
    Task<IEnumerable<ParkedCall>> GetParkedCallsAsync(Guid tenantId, CancellationToken ct = default);
    Task<ParkedCall?> GetParkedCallAsync(string parkSlot, Guid tenantId, CancellationToken ct = default);
}

public record CallResult(
    bool Success,
    string? CallId,
    string? Message
);
