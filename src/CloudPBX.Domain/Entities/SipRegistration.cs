namespace CloudPBX.Domain.Entities;

public class SipRegistration : TenantEntity
{
    public Guid ExtensionId { get; private set; }
    public string Username { get; private set; } = string.Empty;
    public string ContactUri { get; private set; } = string.Empty;
    public string RemoteIp { get; private set; } = string.Empty;
    public int RemotePort { get; private set; }
    public string? UserAgent { get; private set; }
    public string? Transport { get; private set; } = "UDP";
    public DateTime RegisteredAt { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public int Expires { get; private set; } = 3600;
    public bool IsActive { get; private set; } = true;
    public string? CallId { get; private set; }
    public int CSeq { get; private set; }
    public string? NatIp { get; private set; }
    public int? NatPort { get; private set; }
    public string? Via { get; private set; }

    // Navigation
    public Extension? Extension { get; private set; }

    private SipRegistration() { }

    public static SipRegistration Create(Guid tenantId, Guid extensionId, string username,
        string contactUri, string remoteIp, int remotePort, int expires, string? userAgent = null,
        string? transport = "UDP", string? callId = null, int cSeq = 1)
    {
        var reg = new SipRegistration
        {
            Id = Guid.NewGuid(),
            ExtensionId = extensionId,
            Username = username,
            ContactUri = contactUri,
            RemoteIp = remoteIp,
            RemotePort = remotePort,
            Expires = expires,
            UserAgent = userAgent,
            Transport = transport,
            CallId = callId,
            CSeq = cSeq,
            RegisteredAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddSeconds(expires),
            IsActive = true
        };
        reg.SetTenant(tenantId);
        return reg;
    }

    public void Refresh(string contactUri, string remoteIp, int remotePort, int expires)
    {
        ContactUri = contactUri;
        RemoteIp = remoteIp;
        RemotePort = remotePort;
        Expires = expires;
        RegisteredAt = DateTime.UtcNow;
        ExpiresAt = DateTime.UtcNow.AddSeconds(expires);
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetNat(string natIp, int natPort) { NatIp = natIp; NatPort = natPort; }
    public bool IsExpired() => DateTime.UtcNow > ExpiresAt;
    public void Deregister() { IsActive = false; UpdatedAt = DateTime.UtcNow; }
}
