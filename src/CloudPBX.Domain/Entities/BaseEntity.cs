namespace CloudPBX.Domain.Entities;

public abstract class BaseEntity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; protected set; }
    public bool IsDeleted { get; protected set; } = false;
    public string? CreatedBy { get; protected set; }
    public string? UpdatedBy { get; protected set; }

    public void SetCreatedBy(string userId) => CreatedBy = userId;
    public void SetUpdatedBy(string userId)
    {
        UpdatedBy = userId;
        UpdatedAt = DateTime.UtcNow;
    }
    public void SoftDelete() => IsDeleted = true;
}

public abstract class TenantEntity : BaseEntity
{
    public Guid TenantId { get; protected set; }
    public void SetTenant(Guid tenantId) => TenantId = tenantId;
}
