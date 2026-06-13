using CloudPBX.Domain.Enums;
using CloudPBX.Domain.Interfaces;
using CloudPBX.SipCore.Interfaces;
using CloudPBX.SipCore.Models;
using Microsoft.Extensions.Logging;

namespace CloudPBX.SipCore.Services;

/// <summary>
/// SIP Proxy / Call Router - determines where to route each call.
/// Handles: Extension routing, DID routing, IVR, Queue, Ring Group.
/// </summary>
public class SipProxy : ISipProxy
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<SipProxy> _logger;

    public SipProxy(IUnitOfWork uow, ILogger<SipProxy> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public async Task<ProxyResult> RouteCallAsync(SipCallSession session, CancellationToken ct = default)
    {
        var calledNumber = session.CalledNumber;
        var tenantId = session.TenantId;

        _logger.LogDebug("Routing call {CallId}: {Caller} -> {Called}", session.CallId, session.CallerNumber, calledNumber);

        // 1. Check DID routing (inbound from PSTN)
        if (session.Direction == CallDirection.Inbound)
        {
            var did = await _uow.Dids.GetByNumberAsync(calledNumber, ct);
            if (did is not null && did.TenantId == tenantId && did.IsActive)
            {
                session.DidNumber = did.Number;
                return await RouteByDidDestinationAsync(did.DestinationType, did.DestinationId, did.DestinationNumber, session, ct);
            }
        }

        // 2. Check Ring Group
        var ringGroup = await _uow.RingGroups.GetByExtensionAsync(tenantId, calledNumber, ct);
        if (ringGroup is not null && ringGroup.IsActive)
        {
            _logger.LogInformation("Routing to Ring Group: {Name}", ringGroup.Name);
            return new ProxyResult(true, $"ringgroup:{ringGroup.Id}", null, ProxyAction.Forward);
        }

        // 3. Check Call Queue
        var queue = await _uow.CallQueues.GetByExtensionAsync(tenantId, calledNumber, ct);
        if (queue is not null && queue.IsActive)
        {
            _logger.LogInformation("Routing to Queue: {Name}", queue.Name);
            return new ProxyResult(true, $"queue:{queue.Id}", null, ProxyAction.Queue);
        }

        // 4. Check IVR Menu
        var ivr = await _uow.IvrMenus.FirstOrDefaultAsync(m => m.TenantId == tenantId && m.IsActive, ct);
        // (In production, match by DID or extension number)

        // 5. Check Extension (internal routing)
        var extension = await _uow.Extensions.GetByNumberAsync(tenantId, calledNumber, ct);
        if (extension is not null)
        {
            if (extension.Status == Domain.Enums.ExtensionStatus.Suspended)
                return new ProxyResult(false, null, "Extension suspended", ProxyAction.Reject);

            if (extension.DoNotDisturb)
                return new ProxyResult(false, null, "Do Not Disturb", ProxyAction.Voicemail);

            if (extension.CallForwardEnabled && !string.IsNullOrEmpty(extension.CallForwardNumber))
            {
                _logger.LogInformation("Call forward: {Ext} -> {Target}", calledNumber, extension.CallForwardNumber);
                return new ProxyResult(true, extension.CallForwardNumber, null, ProxyAction.Redirect);
            }

            // Get SIP registration for the extension
            var reg = await _uow.SipRegistrations.GetByExtensionAsync(extension.Id, ct);
            if (reg is null || reg.IsExpired())
            {
                _logger.LogWarning("Extension {Ext} not registered", calledNumber);
                return new ProxyResult(false, null, "Extension not registered", ProxyAction.Voicemail);
            }

            return new ProxyResult(true, reg.ContactUri, null, ProxyAction.Forward);
        }

        _logger.LogWarning("No route found for {Called} in tenant {TenantId}", calledNumber, tenantId);
        return new ProxyResult(false, null, "Not Found", ProxyAction.NotFound);
    }

    public Task<bool> ForwardRequestAsync(string callId, string targetUri, CancellationToken ct = default)
    {
        _logger.LogDebug("Forwarding call {CallId} to {Target}", callId, targetUri);
        // In production: use SIPSorcery to forward the SIP INVITE
        return Task.FromResult(true);
    }

    public Task<bool> CancelCallAsync(string callId, CancellationToken ct = default)
    {
        _logger.LogInformation("Cancelling call {CallId}", callId);
        // In production: send SIP CANCEL
        return Task.FromResult(true);
    }

    public Task<bool> TransferCallAsync(string callId, string targetUri, bool attended, CancellationToken ct = default)
    {
        _logger.LogInformation("Transferring call {CallId} to {Target} (attended={Attended})",
            callId, targetUri, attended);
        // In production: send SIP REFER (blind) or re-INVITE (attended)
        return Task.FromResult(true);
    }

    private async Task<ProxyResult> RouteByDidDestinationAsync(
        DidDestinationType type, string? destinationId, string? destinationNumber,
        SipCallSession session, CancellationToken ct)
    {
        return type switch
        {
            DidDestinationType.Extension when !string.IsNullOrEmpty(destinationNumber) =>
                new ProxyResult(true, destinationNumber, null, ProxyAction.Forward),

            DidDestinationType.IvrMenu when !string.IsNullOrEmpty(destinationId) =>
                new ProxyResult(true, $"ivr:{destinationId}", null, ProxyAction.IvrMenu),

            DidDestinationType.Queue when !string.IsNullOrEmpty(destinationId) =>
                new ProxyResult(true, $"queue:{destinationId}", null, ProxyAction.Queue),

            DidDestinationType.RingGroup when !string.IsNullOrEmpty(destinationId) =>
                new ProxyResult(true, $"ringgroup:{destinationId}", null, ProxyAction.Forward),

            DidDestinationType.Voicemail =>
                new ProxyResult(true, $"voicemail:{destinationId}", null, ProxyAction.Voicemail),

            DidDestinationType.ExternalNumber when !string.IsNullOrEmpty(destinationNumber) =>
                new ProxyResult(true, destinationNumber, null, ProxyAction.Redirect),

            _ => new ProxyResult(false, null, "Invalid DID destination", ProxyAction.Reject)
        };
    }
}
