using CloudPBX.Application.Interfaces;
using CloudPBX.Domain.Enums;
using CloudPBX.Domain.Interfaces;
using CloudPBX.PbxEngine.Interfaces;
using CloudPBX.PbxEngine.Models;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace CloudPBX.PbxEngine.Services;

public class PbxCallManager : IPbxCallManager
{
    private readonly IUnitOfWork _uow;
    private readonly IActiveCalls _activeCalls;
    private readonly ILogger<PbxCallManager> _logger;
    private readonly ConcurrentDictionary<string, ParkedCall> _parkedCalls = new();

    public PbxCallManager(IUnitOfWork uow, IActiveCalls activeCalls, ILogger<PbxCallManager> logger)
    {
        _uow = uow;
        _activeCalls = activeCalls;
        _logger = logger;
    }

    public async Task<CallResult> InitiateCallAsync(Guid tenantId, string fromExtension, string toNumber, CancellationToken ct = default)
    {
        var tenant = await _uow.Tenants.GetByIdAsync(tenantId, ct);
        if (tenant is null || tenant.Status == TenantStatus.Suspended)
            return new CallResult(false, null, "Tenant not available.");

        var extension = await _uow.Extensions.GetByNumberAsync(tenantId, fromExtension, ct);
        if (extension is null || extension.Status != ExtensionStatus.Active)
            return new CallResult(false, null, "Extension not available.");

        // Check concurrent call limit
        var activeCount = await _activeCalls.GetActiveCountAsync(tenantId, ct);
        if (activeCount >= tenant.MaxConcurrentCalls)
            return new CallResult(false, null, "Concurrent call limit reached.");

        var callId = Guid.NewGuid().ToString("N");
        _logger.LogInformation("Initiating call {CallId}: {From} -> {To}", callId, fromExtension, toNumber);

        // In production: trigger SIP INVITE via SipServer
        return new CallResult(true, callId, null);
    }

    public async Task<CallResult> TransferCallAsync(string callId, string targetExtension, bool attended, CancellationToken ct = default)
    {
        _logger.LogInformation("Transfer call {CallId} -> {Target} (attended={Attended})", callId, targetExtension, attended);

        if (attended)
        {
            // Attended transfer: put original call on hold, call target, then bridge
            _logger.LogInformation("Attended transfer: {CallId} -> {Target}", callId, targetExtension);
        }
        else
        {
            // Blind transfer: send SIP REFER
            _logger.LogInformation("Blind transfer: {CallId} -> {Target}", callId, targetExtension);
        }

        return new CallResult(true, callId, null);
    }

    public Task<CallResult> ParkCallAsync(string callId, string parkSlot, string parkedBy, CancellationToken ct = default)
    {
        var parkedCall = new ParkedCall
        {
            CallId = callId,
            ParkSlot = parkSlot,
            ParkedBy = parkedBy,
            ParkedAt = DateTime.UtcNow,
            Status = CallParkStatus.Parked
        };

        _parkedCalls[parkSlot] = parkedCall;
        _logger.LogInformation("Call {CallId} parked at slot {Slot} by {By}", callId, parkSlot, parkedBy);

        return Task.FromResult(new CallResult(true, callId, $"Call parked at slot {parkSlot}"));
    }

    public Task<CallResult> PickupParkedCallAsync(string parkSlot, Guid tenantId, string pickupBy, CancellationToken ct = default)
    {
        if (!_parkedCalls.TryGetValue(parkSlot, out var parkedCall))
            return Task.FromResult(new CallResult(false, null, $"No call parked at slot {parkSlot}"));

        if (parkedCall.IsExpired)
        {
            _parkedCalls.TryRemove(parkSlot, out _);
            return Task.FromResult(new CallResult(false, null, "Parked call has expired"));
        }

        parkedCall.Status = CallParkStatus.Retrieved;
        parkedCall.RetrievedBy = pickupBy;
        parkedCall.RetrievedAt = DateTime.UtcNow;
        _parkedCalls.TryRemove(parkSlot, out _);

        _logger.LogInformation("Parked call at slot {Slot} retrieved by {By}", parkSlot, pickupBy);
        return Task.FromResult(new CallResult(true, parkedCall.CallId, null));
    }

    public async Task<CallResult> PickupCallAsync(string targetExtension, Guid tenantId, string pickupBy, CancellationToken ct = default)
    {
        // Call pickup: intercept a ringing call to another extension
        var extension = await _uow.Extensions.GetByNumberAsync(tenantId, targetExtension, ct);
        if (extension is null)
            return new CallResult(false, null, $"Extension {targetExtension} not found.");

        _logger.LogInformation("Call pickup: {PickupBy} picking up call ringing at {Target}", pickupBy, targetExtension);
        // In production: send SIP INVITE with Replaces header
        return new CallResult(true, null, $"Picked up call from {targetExtension}");
    }

    public Task<CallResult> HoldCallAsync(string callId, CancellationToken ct = default)
    {
        _logger.LogInformation("Hold call {CallId}", callId);
        // In production: send re-INVITE with a=sendonly
        return Task.FromResult(new CallResult(true, callId, null));
    }

    public Task<CallResult> UnholdCallAsync(string callId, CancellationToken ct = default)
    {
        _logger.LogInformation("Unhold call {CallId}", callId);
        // In production: send re-INVITE with a=sendrecv
        return Task.FromResult(new CallResult(true, callId, null));
    }

    public Task<CallResult> HangupCallAsync(string callId, string? cause = null, CancellationToken ct = default)
    {
        _logger.LogInformation("Hangup call {CallId} cause={Cause}", callId, cause ?? "Normal");
        // In production: send SIP BYE
        return Task.FromResult(new CallResult(true, callId, null));
    }

    public Task<IEnumerable<ParkedCall>> GetParkedCallsAsync(Guid tenantId, CancellationToken ct = default)
    {
        var calls = _parkedCalls.Values.Where(c => c.TenantId == tenantId && !c.IsExpired);
        return Task.FromResult(calls);
    }

    public Task<ParkedCall?> GetParkedCallAsync(string parkSlot, Guid tenantId, CancellationToken ct = default)
    {
        _parkedCalls.TryGetValue(parkSlot, out var call);
        return Task.FromResult(call?.TenantId == tenantId ? call : null);
    }
}
