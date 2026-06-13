using CloudPBX.Domain.Enums;
using CloudPBX.Domain.Interfaces;
using CloudPBX.PbxEngine.Interfaces;
using Microsoft.Extensions.Logging;

namespace CloudPBX.PbxEngine.Services;

public class RingGroupEngine : IRingGroupEngine
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<RingGroupEngine> _logger;

    public RingGroupEngine(IUnitOfWork uow, ILogger<RingGroupEngine> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public async Task<RingResult> RingGroupAsync(Guid ringGroupId, string callId, string callerNumber, CancellationToken ct = default)
    {
        var ringGroup = await _uow.RingGroups.GetWithMembersAsync(ringGroupId, ct);
        if (ringGroup is null)
            return new RingResult(false, null, null, "Ring group not found");

        var activeMembers = ringGroup.Members
            .Where(m => m.IsActive)
            .OrderBy(m => m.SortOrder)
            .ToList();

        if (!activeMembers.Any())
            return new RingResult(false, null, null, "No active members in ring group");

        _logger.LogInformation("Ring All: {GroupName} ({Count} members) for call {CallId}",
            ringGroup.Name, activeMembers.Count, callId);

        // In production: simultaneously ring all members via SIPSorcery
        // Simulate ring-all behavior
        foreach (var member in activeMembers)
        {
            var reg = await _uow.SipRegistrations.GetByExtensionAsync(member.ExtensionId, ct);
            if (reg is not null && !reg.IsExpired())
            {
                _logger.LogDebug("Ringing member {ExtId} at {Contact}", member.ExtensionId, reg.ContactUri);
            }
        }

        // Return first available member (in production, return whoever answers first)
        var firstMember = activeMembers.First();
        return new RingResult(true, firstMember.ExtensionId.ToString(), null, null);
    }

    public async Task<RingResult> HuntGroupAsync(Guid ringGroupId, string callId, string callerNumber, CancellationToken ct = default)
    {
        var ringGroup = await _uow.RingGroups.GetWithMembersAsync(ringGroupId, ct);
        if (ringGroup is null)
            return new RingResult(false, null, null, "Ring group not found");

        var activeMembers = ringGroup.Members
            .Where(m => m.IsActive)
            .OrderBy(m => m.SortOrder)
            .ToList();

        _logger.LogInformation("Hunt Group: {GroupName} ({Count} members) for call {CallId}",
            ringGroup.Name, activeMembers.Count, callId);

        // Sequential hunt: try each member in order
        foreach (var member in activeMembers)
        {
            var reg = await _uow.SipRegistrations.GetByExtensionAsync(member.ExtensionId, ct);
            if (reg is null || reg.IsExpired())
            {
                _logger.LogDebug("Member {ExtId} not registered, skipping", member.ExtensionId);
                continue;
            }

            _logger.LogInformation("Hunt: trying member {ExtId} (timeout={Timeout}s)",
                member.ExtensionId, member.Timeout);

            // In production: ring this member for member.Timeout seconds, then try next
            // Simulate: return first registered member
            return new RingResult(true, member.ExtensionId.ToString(), null, null);
        }

        return new RingResult(false, null, null, "No members available");
    }
}
