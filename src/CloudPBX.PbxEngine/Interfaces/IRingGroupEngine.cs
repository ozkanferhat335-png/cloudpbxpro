namespace CloudPBX.PbxEngine.Interfaces;

public interface IRingGroupEngine
{
    Task<RingResult> RingGroupAsync(Guid ringGroupId, string callId, string callerNumber, CancellationToken ct = default);
    Task<RingResult> HuntGroupAsync(Guid ringGroupId, string callId, string callerNumber, CancellationToken ct = default);
}

public record RingResult(
    bool Answered,
    string? AnsweredBy,
    string? AnsweredExtension,
    string? Reason
);
