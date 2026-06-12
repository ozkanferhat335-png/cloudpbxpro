using CloudPBX.Domain.Entities;

namespace CloudPBX.Domain.Interfaces;

public interface ITenantRepository : IRepository<Tenant>
{
    Task<Tenant?> GetByDomainAsync(string domain, CancellationToken ct = default);
    Task<IEnumerable<Tenant>> GetByResellerAsync(Guid resellerId, CancellationToken ct = default);
    Task<Tenant?> GetWithExtensionsAsync(Guid tenantId, CancellationToken ct = default);
    Task<bool> DomainExistsAsync(string domain, CancellationToken ct = default);
}

public interface IExtensionRepository : IRepository<Extension>
{
    Task<Extension?> GetByNumberAsync(Guid tenantId, string number, CancellationToken ct = default);
    Task<Extension?> GetBySipUsernameAsync(string sipUsername, CancellationToken ct = default);
    Task<IEnumerable<Extension>> GetByTenantAsync(Guid tenantId, CancellationToken ct = default);
    Task<bool> NumberExistsAsync(Guid tenantId, string number, CancellationToken ct = default);
    Task<Extension?> GetByUserIdAsync(string userId, CancellationToken ct = default);
}

public interface ISipRegistrationRepository : IRepository<SipRegistration>
{
    Task<SipRegistration?> GetActiveByUsernameAsync(string username, CancellationToken ct = default);
    Task<IEnumerable<SipRegistration>> GetActiveByTenantAsync(Guid tenantId, CancellationToken ct = default);
    Task<IEnumerable<SipRegistration>> GetExpiredAsync(CancellationToken ct = default);
    Task<SipRegistration?> GetByExtensionAsync(Guid extensionId, CancellationToken ct = default);
    Task<int> GetActiveCountAsync(Guid tenantId, CancellationToken ct = default);
}

public interface IDidRepository : IRepository<Did>
{
    Task<Did?> GetByNumberAsync(string number, CancellationToken ct = default);
    Task<IEnumerable<Did>> GetByTenantAsync(Guid tenantId, CancellationToken ct = default);
    Task<bool> NumberExistsAsync(string number, CancellationToken ct = default);
}

public interface ICallRecordRepository : IRepository<CallRecord>
{
    Task<IEnumerable<CallRecord>> GetByTenantAsync(Guid tenantId, DateTime from, DateTime to, CancellationToken ct = default);
    Task<IEnumerable<CallRecord>> GetByExtensionAsync(Guid extensionId, DateTime from, DateTime to, CancellationToken ct = default);
    Task<IEnumerable<CallRecord>> GetByCallerAsync(Guid tenantId, string callerNumber, CancellationToken ct = default);
    Task<CallRecord?> GetByCallIdAsync(string callId, CancellationToken ct = default);
    Task<int> GetConcurrentCallCountAsync(Guid tenantId, CancellationToken ct = default);
    Task<Dictionary<string, int>> GetDailyStatsAsync(Guid tenantId, DateTime from, DateTime to, CancellationToken ct = default);
    Task<IEnumerable<CallRecord>> GetPagedAsync(Guid tenantId, int page, int pageSize, CancellationToken ct = default);
}

public interface IIvrMenuRepository : IRepository<IvrMenu>
{
    Task<IEnumerable<IvrMenu>> GetByTenantAsync(Guid tenantId, CancellationToken ct = default);
    Task<IvrMenu?> GetWithOptionsAsync(Guid menuId, CancellationToken ct = default);
}

public interface ICallQueueRepository : IRepository<CallQueue>
{
    Task<IEnumerable<CallQueue>> GetByTenantAsync(Guid tenantId, CancellationToken ct = default);
    Task<CallQueue?> GetByExtensionAsync(Guid tenantId, string extension, CancellationToken ct = default);
    Task<CallQueue?> GetWithAgentsAsync(Guid queueId, CancellationToken ct = default);
}

public interface IRingGroupRepository : IRepository<RingGroup>
{
    Task<IEnumerable<RingGroup>> GetByTenantAsync(Guid tenantId, CancellationToken ct = default);
    Task<RingGroup?> GetByExtensionAsync(Guid tenantId, string extension, CancellationToken ct = default);
    Task<RingGroup?> GetWithMembersAsync(Guid ringGroupId, CancellationToken ct = default);
}

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<IEnumerable<User>> GetByTenantAsync(Guid tenantId, CancellationToken ct = default);
    Task<IEnumerable<User>> GetByResellerAsync(Guid resellerId, CancellationToken ct = default);
    Task<bool> UsernameExistsAsync(string username, CancellationToken ct = default);
    Task<bool> EmailExistsAsync(string email, CancellationToken ct = default);
    Task<User?> GetByRefreshTokenAsync(string refreshToken, CancellationToken ct = default);
}

public interface IResellerRepository : IRepository<Reseller>
{
    Task<Reseller?> GetByApiKeyAsync(string apiKey, CancellationToken ct = default);
    Task<IEnumerable<Reseller>> GetActiveAsync(CancellationToken ct = default);
}

public interface IBillingPlanRepository : IRepository<BillingPlan>
{
    Task<IEnumerable<BillingPlan>> GetActivePublicAsync(CancellationToken ct = default);
}

public interface ISubscriptionRepository : IRepository<Subscription>
{
    Task<Subscription?> GetActiveByTenantAsync(Guid tenantId, CancellationToken ct = default);
    Task<IEnumerable<Subscription>> GetDueForRenewalAsync(DateTime before, CancellationToken ct = default);
}

public interface IInvoiceRepository : IRepository<Invoice>
{
    Task<IEnumerable<Invoice>> GetByTenantAsync(Guid tenantId, CancellationToken ct = default);
    Task<IEnumerable<Invoice>> GetOverdueAsync(CancellationToken ct = default);
    Task<string> GenerateInvoiceNumberAsync(CancellationToken ct = default);
}

public interface IWebhookEndpointRepository : IRepository<WebhookEndpoint>
{
    Task<IEnumerable<WebhookEndpoint>> GetActiveByTenantAsync(Guid tenantId, CancellationToken ct = default);
    Task<IEnumerable<WebhookEndpoint>> GetByEventTypeAsync(Guid tenantId, string eventType, CancellationToken ct = default);
}

public interface IIpBlacklistRepository : IRepository<IpBlacklist>
{
    Task<IpBlacklist?> GetByIpAsync(string ip, CancellationToken ct = default);
    Task<bool> IsBlockedAsync(string ip, CancellationToken ct = default);
    Task<IEnumerable<IpBlacklist>> GetActiveAsync(CancellationToken ct = default);
}
