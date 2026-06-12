using CloudPBX.Domain.Enums;

namespace CloudPBX.Domain.Entities;

public class CallRecord : TenantEntity
{
    public string CallId { get; private set; } = string.Empty;
    public string CallerNumber { get; private set; } = string.Empty;
    public string? CallerName { get; private set; }
    public string CalledNumber { get; private set; } = string.Empty;
    public string? CalledName { get; private set; }
    public Guid? CallerExtensionId { get; private set; }
    public Guid? CalledExtensionId { get; private set; }
    public CallDirection Direction { get; private set; }
    public CallStatus Status { get; private set; } = CallStatus.Initiated;
    public DateTime StartTime { get; private set; }
    public DateTime? AnswerTime { get; private set; }
    public DateTime? EndTime { get; private set; }
    public int Duration { get; private set; } = 0;
    public int BillableDuration { get; private set; } = 0;
    public string? HangupCause { get; private set; }
    public string? RecordingPath { get; private set; }
    public string? RecordingUrl { get; private set; }
    public long RecordingSize { get; private set; }
    public bool IsRecorded { get; private set; } = false;
    public string? DidNumber { get; private set; }
    public string? QueueId { get; private set; }
    public string? AgentId { get; private set; }
    public int WaitTime { get; private set; } = 0;
    public string? TransferredTo { get; private set; }
    public bool IsTransferred { get; private set; } = false;
    public decimal Cost { get; private set; } = 0;
    public string? Notes { get; private set; }
    public string? Tags { get; private set; }
    public string? CrmContactId { get; private set; }
    public string? AiSummary { get; private set; }
    public string? SentimentScore { get; private set; }
    public string? Transcript { get; private set; }

    // Navigation
    public Extension? CallerExtension { get; private set; }
    public Extension? CalledExtension { get; private set; }

    private CallRecord() { }

    public static CallRecord Create(Guid tenantId, string callId, string callerNumber, string calledNumber,
        CallDirection direction, Guid? callerExtId = null, Guid? calledExtId = null)
    {
        var record = new CallRecord
        {
            Id = Guid.NewGuid(),
            CallId = callId,
            CallerNumber = callerNumber,
            CalledNumber = calledNumber,
            Direction = direction,
            CallerExtensionId = callerExtId,
            CalledExtensionId = calledExtId,
            StartTime = DateTime.UtcNow,
            Status = CallStatus.Initiated
        };
        record.SetTenant(tenantId);
        return record;
    }

    public void SetAnswered()
    {
        Status = CallStatus.Answered;
        AnswerTime = DateTime.UtcNow;
    }

    public void SetEnded(string? hangupCause = null)
    {
        Status = CallStatus.Ended;
        EndTime = DateTime.UtcNow;
        HangupCause = hangupCause;
        if (AnswerTime.HasValue)
            Duration = (int)(EndTime.Value - AnswerTime.Value).TotalSeconds;
        BillableDuration = Duration;
    }

    public void SetRecording(string path, string? url, long size)
    {
        IsRecorded = true;
        RecordingPath = path;
        RecordingUrl = url;
        RecordingSize = size;
    }

    public void SetAiAnalysis(string? summary, string? sentiment, string? transcript)
    {
        AiSummary = summary;
        SentimentScore = sentiment;
        Transcript = transcript;
    }

    public void SetCrmContact(string contactId) => CrmContactId = contactId;
    public void SetNotes(string notes) => Notes = notes;
    public void SetCost(decimal cost) => Cost = cost;
    public void SetTransfer(string transferredTo) { IsTransferred = true; TransferredTo = transferredTo; }
    public void SetWaitTime(int seconds) => WaitTime = seconds;
    public void SetQueue(string queueId, string? agentId) { QueueId = queueId; AgentId = agentId; }
    public void SetCallerName(string? name) => CallerName = name;
    public void SetCalledName(string? name) => CalledName = name;
    public void SetDid(string did) => DidNumber = did;
    public void SetFailed(string cause) { Status = CallStatus.Failed; HangupCause = cause; EndTime = DateTime.UtcNow; }
    public void SetBusy() { Status = CallStatus.Busy; EndTime = DateTime.UtcNow; }
    public void SetNoAnswer() { Status = CallStatus.NoAnswer; EndTime = DateTime.UtcNow; }
}
