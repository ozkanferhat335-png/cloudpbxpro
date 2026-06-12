using CloudPBX.Domain.Enums;

namespace CloudPBX.Domain.Entities;

public class Tenant : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Domain { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public TenantStatus Status { get; private set; } = TenantStatus.Active;
    public TenantPlan Plan { get; private set; } = TenantPlan.Basic;
    public int MaxExtensions { get; private set; } = 10;
    public int MaxConcurrentCalls { get; private set; } = 5;
    public int MaxDids { get; private set; } = 5;
    public string? SipDomain { get; private set; }
    public string? LogoUrl { get; private set; }
    public string? TimeZone { get; private set; } = "UTC";
    public string? Language { get; private set; } = "en";
    public string? Country { get; private set; }
    public Guid? ResellerId { get; private set; }
    public DateTime? TrialEndsAt { get; private set; }
    public DateTime? SubscriptionEndsAt { get; private set; }
    public bool RecordingEnabled { get; private set; } = true;
    public bool AiEnabled { get; private set; } = false;
    public string? WebhookUrl { get; private set; }
    public string? WebhookSecret { get; private set; }

    // Navigation
    public ICollection<Extension> Extensions { get; private set; } = new List<Extension>();
    public ICollection<Did> Dids { get; private set; } = new List<Did>();
    public ICollection<IvrMenu> IvrMenus { get; private set; } = new List<IvrMenu>();
    public ICollection<CallQueue> CallQueues { get; private set; } = new List<CallQueue>();
    public ICollection<RingGroup> RingGroups { get; private set; } = new List<RingGroup>();
    public ICollection<SipRegistration> SipRegistrations { get; private set; } = new List<SipRegistration>();

    private Tenant() { }

    public static Tenant Create(string name, string domain, Guid? resellerId = null)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Tenant name is required.");
        if (string.IsNullOrWhiteSpace(domain)) throw new ArgumentException("Domain is required.");

        return new Tenant
        {
            Id = Guid.NewGuid(),
            Name = name,
            Domain = domain.ToLowerInvariant(),
            SipDomain = domain.ToLowerInvariant(),
            ResellerId = resellerId,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Update(string name, string? description, string? timeZone, string? language, string? country)
    {
        Name = name;
        Description = description;
        TimeZone = timeZone;
        Language = language;
        Country = country;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetPlan(TenantPlan plan, int maxExtensions, int maxConcurrentCalls, int maxDids)
    {
        Plan = plan;
        MaxExtensions = maxExtensions;
        MaxConcurrentCalls = maxConcurrentCalls;
        MaxDids = maxDids;
    }

    public void SetWebhook(string? url, string? secret)
    {
        WebhookUrl = url;
        WebhookSecret = secret;
    }

    public void EnableAi() => AiEnabled = true;
    public void DisableAi() => AiEnabled = false;
    public void Suspend() => Status = TenantStatus.Suspended;
    public void Activate() => Status = TenantStatus.Active;
    public void SetSubscriptionEnd(DateTime endsAt) => SubscriptionEndsAt = endsAt;
    public void SetTrialEnd(DateTime endsAt) => TrialEndsAt = endsAt;
}
