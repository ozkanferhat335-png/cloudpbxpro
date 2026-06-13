using CloudPBX.SipCore.Models;

namespace CloudPBX.SipCore.Interfaces;

public interface ISipProxy
{
    Task<ProxyResult> RouteCallAsync(SipCallSession session, CancellationToken ct = default);
    Task<bool> ForwardRequestAsync(string callId, string targetUri, CancellationToken ct = default);
    Task<bool> CancelCallAsync(string callId, CancellationToken ct = default);
    Task<bool> TransferCallAsync(string callId, string targetUri, bool attended, CancellationToken ct = default);
}

public record ProxyResult(
    bool Success,
    string? TargetUri,
    string? Reason,
    ProxyAction Action
);

public enum ProxyAction
{
    Forward,
    Reject,
    Redirect,
    Queue,
    IvrMenu,
    Voicemail,
    Busy,
    NotFound
}
