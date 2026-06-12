using CloudPBX.Domain.Enums;

namespace CloudPBX.Domain.Entities;

public class Did : TenantEntity
{
    public string Number { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public DidDestinationType DestinationType { get; private set; } = DidDestinationType.Extension;
    public string? DestinationId { get; private set; }
    public string? DestinationNumber { get; private set; }
    public bool IsActive { get; private set; } = true;
    public string? Provider { get; private set; }
    public string? ProviderAccountId { get; private set; }
    public string? Country { get; private set; }
    public string? City { get; private set; }
    public decimal MonthlyCost { get; private set; }
    public string? CallerIdName { get; private set; }
    public bool RecordingEnabled { get; private set; } = false;
    public string? TimeConditionId { get; private set; }
    public string? BusinessHoursDestination { get; private set; }
    public string? AfterHoursDestination { get; private set; }

    private Did() { }

    public static Did Create(Guid tenantId, string number, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(number)) throw new ArgumentException("DID number is required.");
        var did = new Did
        {
            Id = Guid.NewGuid(),
            Number = number,
            Description = description,
            CreatedAt = DateTime.UtcNow
        };
        did.SetTenant(tenantId);
        return did;
    }

    public void SetDestination(DidDestinationType type, string? destinationId, string? destinationNumber)
    {
        DestinationType = type;
        DestinationId = destinationId;
        DestinationNumber = destinationNumber;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetTimeCondition(string? timeConditionId, string? businessHours, string? afterHours)
    {
        TimeConditionId = timeConditionId;
        BusinessHoursDestination = businessHours;
        AfterHoursDestination = afterHours;
    }

    public void SetProvider(string provider, string? accountId) { Provider = provider; ProviderAccountId = accountId; }
    public void SetCost(decimal cost) => MonthlyCost = cost;
    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
}
