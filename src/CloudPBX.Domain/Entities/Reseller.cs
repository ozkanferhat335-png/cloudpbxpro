using CloudPBX.Domain.Enums;

namespace CloudPBX.Domain.Entities;

public class Reseller : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string? ContactEmail { get; private set; }
    public string? ContactPhone { get; private set; }
    public string? Website { get; private set; }
    public string? LogoUrl { get; private set; }
    public ResellerStatus Status { get; private set; } = ResellerStatus.Active;
    public int MaxTenants { get; private set; } = 50;
    public decimal CommissionRate { get; private set; } = 0.20m;
    public string? BillingEmail { get; private set; }
    public string? TaxId { get; private set; }
    public string? Address { get; private set; }
    public string? Country { get; private set; }
    public string? ApiKey { get; private set; }
    public string? WhiteLabelDomain { get; private set; }
    public bool WhiteLabelEnabled { get; private set; } = false;

    public ICollection<Tenant> Tenants { get; private set; } = new List<Tenant>();

    private Reseller() { }

    public static Reseller Create(string name, string? contactEmail = null)
    {
        return new Reseller
        {
            Id = Guid.NewGuid(),
            Name = name,
            ContactEmail = contactEmail,
            ApiKey = Guid.NewGuid().ToString("N"),
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Update(string name, string? description, string? contactEmail, string? contactPhone, string? website)
    {
        Name = name;
        Description = description;
        ContactEmail = contactEmail;
        ContactPhone = contactPhone;
        Website = website;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetWhiteLabel(bool enabled, string? domain) { WhiteLabelEnabled = enabled; WhiteLabelDomain = domain; }
    public void SetCommission(decimal rate) => CommissionRate = rate;
    public void RegenerateApiKey() => ApiKey = Guid.NewGuid().ToString("N");
    public void Suspend() => Status = ResellerStatus.Suspended;
    public void Activate() => Status = ResellerStatus.Active;
}
