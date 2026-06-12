using CloudPBX.Domain.Interfaces;
using CloudPBX.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace CloudPBX.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly CloudPbxDbContext _context;
    private IDbContextTransaction? _transaction;

    public ITenantRepository Tenants { get; }
    public IExtensionRepository Extensions { get; }
    public ISipRegistrationRepository SipRegistrations { get; }
    public IDidRepository Dids { get; }
    public ICallRecordRepository CallRecords { get; }
    public IIvrMenuRepository IvrMenus { get; }
    public ICallQueueRepository CallQueues { get; }
    public IRingGroupRepository RingGroups { get; }
    public IUserRepository Users { get; }
    public IResellerRepository Resellers { get; }
    public IBillingPlanRepository BillingPlans { get; }
    public ISubscriptionRepository Subscriptions { get; }
    public IInvoiceRepository Invoices { get; }
    public IWebhookEndpointRepository WebhookEndpoints { get; }
    public IIpBlacklistRepository IpBlacklists { get; }

    public UnitOfWork(CloudPbxDbContext context)
    {
        _context = context;
        Tenants = new TenantRepository(context);
        Extensions = new ExtensionRepository(context);
        SipRegistrations = new SipRegistrationRepository(context);
        Dids = new DidRepository(context);
        CallRecords = new CallRecordRepository(context);
        IvrMenus = new IvrMenuRepository(context);
        CallQueues = new CallQueueRepository(context);
        RingGroups = new RingGroupRepository(context);
        Users = new UserRepository(context);
        Resellers = new ResellerRepository(context);
        BillingPlans = new BillingPlanRepository(context);
        Subscriptions = new SubscriptionRepository(context);
        Invoices = new InvoiceRepository(context);
        WebhookEndpoints = new WebhookEndpointRepository(context);
        IpBlacklists = new IpBlacklistRepository(context);
    }

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await _context.SaveChangesAsync(ct);

    public async Task BeginTransactionAsync(CancellationToken ct = default)
        => _transaction = await _context.Database.BeginTransactionAsync(ct);

    public async Task CommitTransactionAsync(CancellationToken ct = default)
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync(ct);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken ct = default)
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync(ct);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
