using CloudPBX.Domain.Enums;

namespace CloudPBX.SipCore.Models;

public class SipCallSession
{
    public string CallId { get; set; } = string.Empty;
    public Guid TenantId { get; set; }
    public string CallerNumber { get; set; } = string.Empty;
    public string CallerUri { get; set; } = string.Empty;
    public string CalledNumber { get; set; } = string.Empty;
    public string CalledUri { get; set; } = string.Empty;
    public CallDirection Direction { get; set; }
    public SipCallState State { get; set; } = SipCallState.Initiating;
    public DateTime StartTime { get; set; } = DateTime.UtcNow;
    public DateTime? AnswerTime { get; set; }
    public DateTime? EndTime { get; set; }
    public string? RecordingPath { get; set; }
    public bool IsRecording { get; set; }
    public string? QueueId { get; set; }
    public string? AgentId { get; set; }
    public string? IvrMenuId { get; set; }
    public string? ParkSlot { get; set; }
    public bool IsParked { get; set; }
    public bool IsTransferred { get; set; }
    public string? TransferTarget { get; set; }
    public string? DidNumber { get; set; }
    public string? CallerName { get; set; }
    public string? CalledName { get; set; }
    public string? HangupCause { get; set; }
    public string? RemoteIp { get; set; }
    public int RemotePort { get; set; }
    public string? LocalSdp { get; set; }
    public string? RemoteSdp { get; set; }
    public string? Via { get; set; }
    public string? Contact { get; set; }
    public string? UserAgent { get; set; }
    public int CSeq { get; set; }
    public string? FromTag { get; set; }
    public string? ToTag { get; set; }
    public Dictionary<string, string> Headers { get; set; } = new();

    public int DurationSeconds => (int)((EndTime ?? DateTime.UtcNow) - StartTime).TotalSeconds;
    public int TalkSeconds => AnswerTime.HasValue
        ? (int)((EndTime ?? DateTime.UtcNow) - AnswerTime.Value).TotalSeconds
        : 0;
}

public enum SipCallState
{
    Initiating,
    Ringing,
    Answered,
    OnHold,
    Transferring,
    Parked,
    Ended,
    Failed
}
