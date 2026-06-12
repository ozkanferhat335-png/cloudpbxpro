using CloudPBX.Domain.Entities;
using CloudPBX.Domain.Interfaces;
using CloudPBX.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CloudPBX.Infrastructure.Repositories;

public class TenantRepository : GenericRepository<Tenant>, ITenantRepository
{
    public TenantRepository(CloudPbxDbContext context) : base(context) { }

    public async Task<Tenant?> GetByDomainAsync(string domain, CancellationToken ct = default)
        => await _dbSet.FirstOrDefaultAsync(t => t.Domain == domain.ToLowerInvariant(), ct);

    public async Task<IEnumerable<Tenant>> GetByResellerAsync(Guid resellerId, CancellationToken ct = default)
        => await _dbSet.Where(t => t.ResellerId == resellerId).ToListAsync(ct);

    public async Task<Tenant?> GetWithExtensionsAsync(Guid tenantId, CancellationToken ct = default)
        => await _dbSet.Include(t => t.Extensions).FirstOrDefaultAsync(t => t.Id == tenantId, ct);

    public async Task<bool> DomainExistsAsync(string domain, CancellationToken ct = default)
        => await _dbSet.AnyAsync(t => t.Domain == domain.ToLowerInvariant(), ct);
}

public class ExtensionRepository : GenericRepository<Extension>, IExtensionRepository
{
    public ExtensionRepository(CloudPbxDbContext context) : base(context) { }

    public async Task<Extension?> GetByNumberAsync(Guid tenantId, string number, CancellationToken ct = default)
        => await _dbSet.FirstOrDefaultAsync(e => e.TenantId == tenantId && e.Number == number, ct);

    public async Task<Extension?> GetBySipUsernameAsync(string sipUsername, CancellationToken ct = default)
        => await _dbSet.FirstOrDefaultAsync(e => e.SipUsername == sipUsername.ToLowerInvariant(), ct);

    public async Task<IEnumerable<Extension>> GetByTenantAsync(Guid tenantId, CancellationToken ct = default)
        => await _dbSet.Where(e => e.TenantId == tenantId).ToListAsync(ct);

    public async Task<bool> NumberExistsAsync(Guid tenantId, string number, CancellationToken ct = default)
        => await _dbSet.AnyAsync(e => e.TenantId == tenantId && e.Number == number, ct);

    public async Task<Extension?> GetByUserIdAsync(string userId, CancellationToken ct = default)
        => await _dbSet.FirstOrDefaultAsync(e => e.UserId == userId, ct);
}

public class SipRegistrationRepository : GenericRepository<SipRegistration>, ISipRegistrationRepository
{
    public SipRegistrationRepository(CloudPbxDbContext context) : base(context) { }

    public async Task<SipRegistration?> GetActiveByUsernameAsync(string username, CancellationToken ct = default)
        => await _dbSet.FirstOrDefaultAsync(r => r.Username == username && r.IsActive && r.ExpiresAt > DateTime.UtcNow, ct);

    public async Task<IEnumerable<SipRegistration>> GetActiveByTenantAsync(Guid tenantId, CancellationToken ct = default)
        => await _dbSet.Where(r => r.TenantId == tenantId && r.IsActive && r.ExpiresAt > DateTime.UtcNow).ToListAsync(ct);

    public async Task<IEnumerable<SipRegistration>> GetExpiredAsync(CancellationToken ct = default)
        => await _dbSet.Where(r => r.IsActive && r.ExpiresAt <= DateTime.UtcNow).ToListAsync(ct);

    public async Task<SipRegistration?> GetByExtensionAsync(Guid extensionId, CancellationToken ct = default)
        => await _dbSet.FirstOrDefaultAsync(r => r.ExtensionId == extensionId && r.IsActive, ct);

    public async Task<int> GetActiveCountAsync(Guid tenantId, CancellationToken ct = default)
        => await _dbSet.CountAsync(r => r.TenantId == tenantId && r.IsActive && r.ExpiresAt > DateTime.UtcNow, ct);
}

public class DidRepository : GenericRepository<Did>, IDidRepository
{
    public DidRepository(CloudPbxDbContext context) : base(context) { }

    public async Task<Did?> GetByNumberAsync(string number, CancellationToken ct = default)
        => await _dbSet.FirstOrDefaultAsync(d => d.Number == number, ct);

    public async Task<IEnumerable<Did>> GetByTenantAsync(Guid tenantId, CancellationToken ct = default)
        => await _dbSet.Where(d => d.TenantId == tenantId).ToListAsync(ct);

    public async Task<bool> NumberExistsAsync(string number, CancellationToken ct = default)
        => await _dbSet.AnyAsync(d => d.Number == number, ct);
}

public class CallRecordRepository : GenericRepository<CallRecord>, ICallRecordRepository
{
    public CallRecordRepository(CloudPbxDbContext context) : base(context) { }

    public async Task<IEnumerable<CallRecord>> GetByTenantAsync(Guid tenantId, DateTime from, DateTime to, CancellationToken ct = default)
        => await _dbSet.Where(c => c.TenantId == tenantId && c.StartTime >= from && c.StartTime <= to)
            .OrderByDescending(c => c.StartTime).ToListAsync(ct);

    public async Task<IEnumerable<CallRecord>> GetByExtensionAsync(Guid extensionId, DateTime from, DateTime to, CancellationToken ct = default)
        => await _dbSet.Where(c => (c.CallerExtensionId == extensionId || c.CalledExtensionId == extensionId)
            && c.StartTime >= from && c.StartTime <= to).OrderByDescending(c => c.StartTime).ToListAsync(ct);

    public async Task<IEnumerable<CallRecord>> GetByCallerAsync(Guid tenantId, string callerNumber, CancellationToken ct = default)
        => await _dbSet.Where(c => c.TenantId == tenantId && c.CallerNumber == callerNumber)
            .OrderByDescending(c => c.StartTime).Take(100).ToListAsync(ct);

    public async Task<CallRecord?> GetByCallIdAsync(string callId, CancellationToken ct = default)
        => await _dbSet.FirstOrDefaultAsync(c => c.CallId == callId, ct);

    public async Task<int> GetConcurrentCallCountAsync(Guid tenantId, CancellationToken ct = default)
        => await _dbSet.CountAsync(c => c.TenantId == tenantId &&
            c.Status == Domain.Enums.CallStatus.Answered && c.EndTime == null, ct);

    public async Task<Dictionary<string, int>> GetDailyStatsAsync(Guid tenantId, DateTime from, DateTime to, CancellationToken ct = default)
    {
        var records = await _dbSet.Where(c => c.TenantId == tenantId && c.StartTime >= from && c.StartTime <= to)
            .ToListAsync(ct);
        return records.GroupBy(c => c.StartTime.Date.ToString("yyyy-MM-dd"))
            .ToDictionary(g => g.Key, g => g.Count());
    }

    public async Task<IEnumerable<CallRecord>> GetPagedAsync(Guid tenantId, int page, int pageSize, CancellationToken ct = default)
        => await _dbSet.Where(c => c.TenantId == tenantId)
            .OrderByDescending(c => c.StartTime)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
}

public class IvrMenuRepository : GenericRepository<IvrMenu>, IIvrMenuRepository
{
    public IvrMenuRepository(CloudPbxDbContext context) : base(context) { }

    public async Task<IEnumerable<IvrMenu>> GetByTenantAsync(Guid tenantId, CancellationToken ct = default)
        => await _dbSet.Where(m => m.TenantId == tenantId).ToListAsync(ct);

    public async Task<IvrMenu?> GetWithOptionsAsync(Guid menuId, CancellationToken ct = default)
        => await _dbSet.Include(m => m.Options).FirstOrDefaultAsync(m => m.Id == menuId, ct);
}

public class CallQueueRepository : GenericRepository<CallQueue>, ICallQueueRepository
{
    public CallQueueRepository(CloudPbxDbContext context) : base(context) { }

    public async Task<IEnumerable<CallQueue>> GetByTenantAsync(Guid tenantId, CancellationToken ct = default)
        => await _dbSet.Where(q => q.TenantId == tenantId).ToListAsync(ct);

    public async Task<CallQueue?> GetByExtensionAsync(Guid tenantId, string extension, CancellationToken ct = default)
        => await _dbSet.FirstOrDefaultAsync(q => q.TenantId == tenantId && q.Extension == extension, ct);

    public async Task<CallQueue?> GetWithAgentsAsync(Guid queueId, CancellationToken ct = default)
        => await _dbSet.Include(q => q.Agents).ThenInclude(a => a.Extension)
            .FirstOrDefaultAsync(q => q.Id == queueId, ct);
}

public class RingGroupRepository : GenericRepository<RingGroup>, IRingGroupRepository
{
    public RingGroupRepository(CloudPbxDbContext context) : base(context) { }

    public async Task<IEnumerable<RingGroup>> GetByTenantAsync(Guid tenantId, CancellationToken ct = default)
        => await _dbSet.Where(g => g.TenantId == tenantId).ToListAsync(ct);

    public async Task<RingGroup?> GetByExtensionAsync(Guid tenantId, string extension, CancellationToken ct = default)
        => await _dbSet.FirstOrDefaultAsync(g => g.TenantId == tenantId && g.Extension == extension, ct);

    public async Task<RingGroup?> GetWithMembersAsync(Guid ringGroupId, CancellationToken ct = default)
        => await _dbSet.Include(g => g.Members).ThenInclude(m => m.Extension)
            .FirstOrDefaultAsync(g => g.Id == ringGroupId, ct);
}

public class UserRepository : GenericRepository<User>, IUserRepository
{
    public UserRepository(CloudPbxDbContext context) : base(context) { }

    public async Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default)
        => await _dbSet.FirstOrDefaultAsync(u => u.Username == username.ToLowerInvariant(), ct);

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
        => await _dbSet.FirstOrDefaultAsync(u => u.Email == email.ToLowerInvariant(), ct);

    public async Task<IEnumerable<User>> GetByTenantAsync(Guid tenantId, CancellationToken ct = default)
        => await _dbSet.Where(u => u.TenantId == tenantId).ToListAsync(ct);

    public async Task<IEnumerable<User>> GetByResellerAsync(Guid resellerId, CancellationToken ct = default)
        => await _dbSet.Where(u => u.ResellerId == resellerId).ToListAsync(ct);

    public async Task<bool> UsernameExistsAsync(string username, CancellationToken ct = default)
        => await _dbSet.AnyAsync(u => u.Username == username.ToLowerInvariant(), ct);

    public async Task<bool> EmailExistsAsync(string email, CancellationToken ct = default)
        => await _dbSet.AnyAsync(u => u.Email == email.ToLowerInvariant(), ct);

    public async Task<User?> GetByRefreshTokenAsync(string refreshToken, CancellationToken ct = default)
        => await _dbSet.FirstOrDefaultAsync(u => u.RefreshToken == refreshToken && u.RefreshTokenExpiry > DateTime.UtcNow, ct);
}

public class ResellerRepository : GenericRepository<Reseller>, IResellerRepository
{
    public ResellerRepository(CloudPbxDbContext context) : base(context) { }

    public async Task<Reseller?> GetByApiKeyAsync(string apiKey, CancellationToken ct = default)
        => await _dbSet.FirstOrDefaultAsync(r => r.ApiKey == apiKey, ct);

    public async Task<IEnumerable<Reseller>> GetActiveAsync(CancellationToken ct = default)
        => await _dbSet.Where(r => r.Status == Domain.Enums.ResellerStatus.Active).ToListAsync(ct);
}

public class BillingPlanRepository : GenericRepository<BillingPlan>, IBillingPlanRepository
{
    public BillingPlanRepository(CloudPbxDbContext context) : base(context) { }

    public async Task<IEnumerable<BillingPlan>> GetActivePublicAsync(CancellationToken ct = default)
        => await _dbSet.Where(p => p.IsActive && p.IsPublic).ToListAsync(ct);
}

public class SubscriptionRepository : GenericRepository<Subscription>, ISubscriptionRepository
{
    public SubscriptionRepository(CloudPbxDbContext context) : base(context) { }

    public async Task<Subscription?> GetActiveByTenantAsync(Guid tenantId, CancellationToken ct = default)
        => await _dbSet.Include(s => s.BillingPlan)
            .FirstOrDefaultAsync(s => s.TenantId == tenantId && s.Status == Domain.Enums.SubscriptionStatus.Active, ct);

    public async Task<IEnumerable<Subscription>> GetDueForRenewalAsync(DateTime before, CancellationToken ct = default)
        => await _dbSet.Where(s => s.AutoRenew && s.Status == Domain.Enums.SubscriptionStatus.Active
            && s.NextBillingDate <= before).ToListAsync(ct);
}

public class InvoiceRepository : GenericRepository<Invoice>, IInvoiceRepository
{
    public InvoiceRepository(CloudPbxDbContext context) : base(context) { }

    public async Task<IEnumerable<Invoice>> GetByTenantAsync(Guid tenantId, CancellationToken ct = default)
        => await _dbSet.Where(i => i.TenantId == tenantId).OrderByDescending(i => i.IssuedAt).ToListAsync(ct);

    public async Task<IEnumerable<Invoice>> GetOverdueAsync(CancellationToken ct = default)
        => await _dbSet.Where(i => i.Status == Domain.Enums.InvoiceStatus.Sent && i.DueDate < DateTime.UtcNow).ToListAsync(ct);

    public async Task<string> GenerateInvoiceNumberAsync(CancellationToken ct = default)
    {
        var count = await _dbSet.CountAsync(ct);
        return $"INV-{DateTime.UtcNow:yyyyMM}-{(count + 1):D6}";
    }
}

public class WebhookEndpointRepository : GenericRepository<WebhookEndpoint>, IWebhookEndpointRepository
{
    public WebhookEndpointRepository(CloudPbxDbContext context) : base(context) { }

    public async Task<IEnumerable<WebhookEndpoint>> GetActiveByTenantAsync(Guid tenantId, CancellationToken ct = default)
        => await _dbSet.Where(w => w.TenantId == tenantId && w.IsActive).ToListAsync(ct);

    public async Task<IEnumerable<WebhookEndpoint>> GetByEventTypeAsync(Guid tenantId, string eventType, CancellationToken ct = default)
        => await _dbSet.Where(w => w.TenantId == tenantId && w.IsActive && w.Events.Contains(eventType)).ToListAsync(ct);
}

public class IpBlacklistRepository : GenericRepository<IpBlacklist>, IIpBlacklistRepository
{
    public IpBlacklistRepository(CloudPbxDbContext context) : base(context) { }

    public async Task<IpBlacklist?> GetByIpAsync(string ip, CancellationToken ct = default)
        => await _dbSet.FirstOrDefaultAsync(b => b.IpAddress == ip && b.IsActive, ct);

    public async Task<bool> IsBlockedAsync(string ip, CancellationToken ct = default)
        => await _dbSet.AnyAsync(b => b.IpAddress == ip && b.IsActive &&
            (!b.ExpiresAt.HasValue || b.ExpiresAt.Value > DateTime.UtcNow), ct);

    public async Task<IEnumerable<IpBlacklist>> GetActiveAsync(CancellationToken ct = default)
        => await _dbSet.Where(b => b.IsActive && (!b.ExpiresAt.HasValue || b.ExpiresAt.Value > DateTime.UtcNow)).ToListAsync(ct);
}
