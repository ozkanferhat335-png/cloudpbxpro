using System.Linq.Expressions;

namespace CloudPBX.Domain.Interfaces;

public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default);
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
    Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
    Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
    Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default);
    Task AddAsync(T entity, CancellationToken ct = default);
    Task AddRangeAsync(IEnumerable<T> entities, CancellationToken ct = default);
    void Update(T entity);
    void Remove(T entity);
    void RemoveRange(IEnumerable<T> entities);
}

public interface IUnitOfWork : IDisposable
{
    ITenantRepository Tenants { get; }
    IExtensionRepository Extensions { get; }
    ISipRegistrationRepository SipRegistrations { get; }
    IDidRepository Dids { get; }
    ICallRecordRepository CallRecords { get; }
    IIvrMenuRepository IvrMenus { get; }
    ICallQueueRepository CallQueues { get; }
    IRingGroupRepository RingGroups { get; }
    IUserRepository Users { get; }
    IResellerRepository Resellers { get; }
    IBillingPlanRepository BillingPlans { get; }
    ISubscriptionRepository Subscriptions { get; }
    IInvoiceRepository Invoices { get; }
    IWebhookEndpointRepository WebhookEndpoints { get; }
    IIpBlacklistRepository IpBlacklists { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
    Task BeginTransactionAsync(CancellationToken ct = default);
    Task CommitTransactionAsync(CancellationToken ct = default);
    Task RollbackTransactionAsync(CancellationToken ct = default);
}
