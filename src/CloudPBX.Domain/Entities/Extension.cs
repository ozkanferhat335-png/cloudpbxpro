using CloudPBX.Domain.Enums;

namespace CloudPBX.Domain.Entities;

public class Extension : TenantEntity
{
    public string Number { get; private set; } = string.Empty;
    public string DisplayName { get; private set; } = string.Empty;
    public string? FirstName { get; private set; }
    public string? LastName { get; private set; }
    public string? Email { get; private set; }
    public string SipUsername { get; private set; } = string.Empty;
    public string SipPasswordHash { get; private set; } = string.Empty;
    public ExtensionStatus Status { get; private set; } = ExtensionStatus.Active;
    public ExtensionType Type { get; private set; } = ExtensionType.SipPhone;
    public string? VoicemailPin { get; private set; }
    public bool VoicemailEnabled { get; private set; } = true;
    public bool DoNotDisturb { get; private set; } = false;
    public bool CallForwardEnabled { get; private set; } = false;
    public string? CallForwardNumber { get; private set; }
    public int CallForwardTimeout { get; private set; } = 30;
    public string? OutboundCallerId { get; private set; }
    public string? OutboundCallerName { get; private set; }
    public int MaxConcurrentCalls { get; private set; } = 2;
    public string? Department { get; private set; }
    public string? Title { get; private set; }
    public string? MobileNumber { get; private set; }
    public bool RecordingEnabled { get; private set; } = false;
    public string? UserId { get; private set; }
    public DateTime? LastSeen { get; private set; }

    // Navigation
    public ICollection<SipRegistration> SipRegistrations { get; private set; } = new List<SipRegistration>();
    public ICollection<CallRecord> CallRecords { get; private set; } = new List<CallRecord>();

    private Extension() { }

    public static Extension Create(Guid tenantId, string number, string displayName, string sipUsername, string sipPasswordHash)
    {
        if (string.IsNullOrWhiteSpace(number)) throw new ArgumentException("Extension number is required.");
        if (string.IsNullOrWhiteSpace(sipUsername)) throw new ArgumentException("SIP username is required.");

        var ext = new Extension
        {
            Id = Guid.NewGuid(),
            Number = number,
            DisplayName = displayName,
            SipUsername = sipUsername.ToLowerInvariant(),
            SipPasswordHash = sipPasswordHash,
            CreatedAt = DateTime.UtcNow
        };
        ext.SetTenant(tenantId);
        return ext;
    }

    public void Update(string displayName, string? firstName, string? lastName, string? email,
        string? department, string? title, string? mobileNumber)
    {
        DisplayName = displayName;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Department = department;
        Title = title;
        MobileNumber = mobileNumber;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetCallForward(bool enabled, string? number, int timeout = 30)
    {
        CallForwardEnabled = enabled;
        CallForwardNumber = number;
        CallForwardTimeout = timeout;
    }

    public void SetDoNotDisturb(bool enabled) => DoNotDisturb = enabled;
    public void SetRecording(bool enabled) => RecordingEnabled = enabled;
    public void SetVoicemail(bool enabled, string? pin) { VoicemailEnabled = enabled; VoicemailPin = pin; }
    public void SetOutboundCallerId(string? number, string? name) { OutboundCallerId = number; OutboundCallerName = name; }
    public void SetUserId(string userId) => UserId = userId;
    public void UpdateLastSeen() => LastSeen = DateTime.UtcNow;
    public void UpdatePassword(string hash) => SipPasswordHash = hash;
    public void Suspend() => Status = ExtensionStatus.Suspended;
    public void Activate() => Status = ExtensionStatus.Active;
}
