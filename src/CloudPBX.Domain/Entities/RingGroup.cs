using CloudPBX.Domain.Enums;

namespace CloudPBX.Domain.Entities;

public class RingGroup : TenantEntity
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string Extension { get; private set; } = string.Empty;
    public RingGroupStrategy Strategy { get; private set; } = RingGroupStrategy.RingAll;
    public int Timeout { get; private set; } = 30;
    public string? NoAnswerDestination { get; private set; }
    public bool IsActive { get; private set; } = true;
    public string? CallerIdPrefix { get; private set; }
    public bool RecordingEnabled { get; private set; } = false;

    public ICollection<RingGroupMember> Members { get; private set; } = new List<RingGroupMember>();

    private RingGroup() { }

    public static RingGroup Create(Guid tenantId, string name, string extension, RingGroupStrategy strategy = RingGroupStrategy.RingAll)
    {
        var group = new RingGroup
        {
            Id = Guid.NewGuid(),
            Name = name,
            Extension = extension,
            Strategy = strategy,
            CreatedAt = DateTime.UtcNow
        };
        group.SetTenant(tenantId);
        return group;
    }

    public void Update(string name, string? description, RingGroupStrategy strategy, int timeout)
    {
        Name = name;
        Description = description;
        Strategy = strategy;
        Timeout = timeout;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
}

public class RingGroupMember : TenantEntity
{
    public Guid RingGroupId { get; private set; }
    public Guid ExtensionId { get; private set; }
    public int SortOrder { get; private set; } = 1;
    public int Timeout { get; private set; } = 30;
    public bool IsActive { get; private set; } = true;

    public RingGroup? RingGroup { get; private set; }
    public Extension? Extension { get; private set; }

    private RingGroupMember() { }

    public static RingGroupMember Create(Guid tenantId, Guid ringGroupId, Guid extensionId, int sortOrder = 1)
    {
        var member = new RingGroupMember
        {
            Id = Guid.NewGuid(),
            RingGroupId = ringGroupId,
            ExtensionId = extensionId,
            SortOrder = sortOrder,
            CreatedAt = DateTime.UtcNow
        };
        member.SetTenant(tenantId);
        return member;
    }
}
