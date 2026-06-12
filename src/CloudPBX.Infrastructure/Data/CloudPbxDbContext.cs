using CloudPBX.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CloudPBX.Infrastructure.Data;

public class CloudPbxDbContext : DbContext
{
    public CloudPbxDbContext(DbContextOptions<CloudPbxDbContext> options) : base(options) { }

    // Core entities
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Reseller> Resellers => Set<Reseller>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Extension> Extensions => Set<Extension>();
    public DbSet<SipRegistration> SipRegistrations => Set<SipRegistration>();
    public DbSet<Did> Dids => Set<Did>();
    public DbSet<CallRecord> CallRecords => Set<CallRecord>();

    // PBX entities
    public DbSet<IvrMenu> IvrMenus => Set<IvrMenu>();
    public DbSet<IvrOption> IvrOptions => Set<IvrOption>();
    public DbSet<CallQueue> CallQueues => Set<CallQueue>();
    public DbSet<QueueAgent> QueueAgents => Set<QueueAgent>();
    public DbSet<RingGroup> RingGroups => Set<RingGroup>();
    public DbSet<RingGroupMember> RingGroupMembers => Set<RingGroupMember>();

    // Billing entities
    public DbSet<BillingPlan> BillingPlans => Set<BillingPlan>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceItem> InvoiceItems => Set<InvoiceItem>();

    // Webhook entities
    public DbSet<WebhookEndpoint> WebhookEndpoints => Set<WebhookEndpoint>();
    public DbSet<WebhookDelivery> WebhookDeliveries => Set<WebhookDelivery>();

    // Security entities
    public DbSet<IpBlacklist> IpBlacklists => Set<IpBlacklist>();
    public DbSet<RateLimitRule> RateLimitRules => Set<RateLimitRule>();
    public DbSet<SecurityEvent> SecurityEvents => Set<SecurityEvent>();
    public DbSet<GeoBlock> GeoBlocks => Set<GeoBlock>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all configurations from assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CloudPbxDbContext).Assembly);

        // Global query filters for soft delete
        modelBuilder.Entity<Tenant>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Extension>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<User>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<CallRecord>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Did>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<IvrMenu>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<CallQueue>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<RingGroup>().HasQueryFilter(e => !e.IsDeleted);

        // Tenant
        modelBuilder.Entity<Tenant>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Domain).IsUnique();
            e.Property(x => x.Name).HasMaxLength(200).IsRequired();
            e.Property(x => x.Domain).HasMaxLength(255).IsRequired();
            e.HasMany(x => x.Extensions).WithOne().HasForeignKey(x => x.TenantId);
            e.HasMany(x => x.Dids).WithOne().HasForeignKey(x => x.TenantId);
            e.HasMany(x => x.IvrMenus).WithOne().HasForeignKey(x => x.TenantId);
            e.HasMany(x => x.CallQueues).WithOne().HasForeignKey(x => x.TenantId);
            e.HasMany(x => x.RingGroups).WithOne().HasForeignKey(x => x.TenantId);
            e.HasMany(x => x.SipRegistrations).WithOne().HasForeignKey(x => x.TenantId);
        });

        // Reseller
        modelBuilder.Entity<Reseller>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(200).IsRequired();
            e.HasIndex(x => x.ApiKey).IsUnique();
            e.HasMany(x => x.Tenants).WithOne().HasForeignKey(x => x.ResellerId);
        });

        // User
        modelBuilder.Entity<User>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Username).IsUnique();
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.Username).HasMaxLength(100).IsRequired();
            e.Property(x => x.Email).HasMaxLength(255).IsRequired();
            e.Property(x => x.PasswordHash).HasMaxLength(500).IsRequired();
        });

        // Extension
        modelBuilder.Entity<Extension>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.TenantId, x.Number }).IsUnique();
            e.HasIndex(x => x.SipUsername).IsUnique();
            e.Property(x => x.Number).HasMaxLength(20).IsRequired();
            e.Property(x => x.SipUsername).HasMaxLength(100).IsRequired();
            e.HasMany(x => x.SipRegistrations).WithOne(x => x.Extension).HasForeignKey(x => x.ExtensionId);
            e.HasMany(x => x.CallRecords).WithOne(x => x.CallerExtension).HasForeignKey(x => x.CallerExtensionId);
        });

        // SipRegistration
        modelBuilder.Entity<SipRegistration>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Username);
            e.HasIndex(x => x.ExpiresAt);
            e.Property(x => x.Username).HasMaxLength(100).IsRequired();
            e.Property(x => x.ContactUri).HasMaxLength(500).IsRequired();
            e.Property(x => x.RemoteIp).HasMaxLength(50).IsRequired();
        });

        // Did
        modelBuilder.Entity<Did>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Number).IsUnique();
            e.Property(x => x.Number).HasMaxLength(30).IsRequired();
        });

        // CallRecord
        modelBuilder.Entity<CallRecord>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.CallId).IsUnique();
            e.HasIndex(x => new { x.TenantId, x.StartTime });
            e.HasIndex(x => x.CallerNumber);
            e.HasIndex(x => x.CalledNumber);
            e.Property(x => x.CallId).HasMaxLength(100).IsRequired();
            e.Property(x => x.CallerNumber).HasMaxLength(30).IsRequired();
            e.Property(x => x.CalledNumber).HasMaxLength(30).IsRequired();
        });

        // IvrMenu
        modelBuilder.Entity<IvrMenu>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(200).IsRequired();
            e.HasMany(x => x.Options).WithOne(x => x.IvrMenu).HasForeignKey(x => x.IvrMenuId);
        });

        // IvrOption
        modelBuilder.Entity<IvrOption>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.IvrMenuId, x.Digit }).IsUnique();
            e.Property(x => x.Digit).HasMaxLength(5).IsRequired();
        });

        // CallQueue
        modelBuilder.Entity<CallQueue>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.TenantId, x.Extension }).IsUnique();
            e.Property(x => x.Name).HasMaxLength(200).IsRequired();
            e.HasMany(x => x.Agents).WithOne(x => x.Queue).HasForeignKey(x => x.QueueId);
        });

        // QueueAgent
        modelBuilder.Entity<QueueAgent>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.QueueId, x.ExtensionId }).IsUnique();
        });

        // RingGroup
        modelBuilder.Entity<RingGroup>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.TenantId, x.Extension }).IsUnique();
            e.Property(x => x.Name).HasMaxLength(200).IsRequired();
            e.HasMany(x => x.Members).WithOne(x => x.RingGroup).HasForeignKey(x => x.RingGroupId);
        });

        // RingGroupMember
        modelBuilder.Entity<RingGroupMember>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.RingGroupId, x.ExtensionId }).IsUnique();
        });

        // BillingPlan
        modelBuilder.Entity<BillingPlan>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(200).IsRequired();
            e.Property(x => x.BasePrice).HasPrecision(18, 4);
            e.Property(x => x.PricePerUser).HasPrecision(18, 4);
            e.Property(x => x.PricePerMinute).HasPrecision(18, 6);
        });

        // Subscription
        modelBuilder.Entity<Subscription>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.TenantId);
            e.Property(x => x.Amount).HasPrecision(18, 4);
            e.Property(x => x.OverageAmount).HasPrecision(18, 4);
            e.HasMany(x => x.Invoices).WithOne(x => x.Subscription).HasForeignKey(x => x.SubscriptionId);
        });

        // Invoice
        modelBuilder.Entity<Invoice>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.InvoiceNumber).IsUnique();
            e.Property(x => x.SubTotal).HasPrecision(18, 4);
            e.Property(x => x.TaxAmount).HasPrecision(18, 4);
            e.Property(x => x.TotalAmount).HasPrecision(18, 4);
            e.HasMany(x => x.Items).WithOne(x => x.Invoice).HasForeignKey(x => x.InvoiceId);
        });

        // InvoiceItem
        modelBuilder.Entity<InvoiceItem>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Quantity).HasPrecision(18, 4);
            e.Property(x => x.UnitPrice).HasPrecision(18, 4);
            e.Property(x => x.Total).HasPrecision(18, 4);
        });

        // WebhookEndpoint
        modelBuilder.Entity<WebhookEndpoint>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Url).HasMaxLength(500).IsRequired();
            e.HasMany(x => x.Deliveries).WithOne(x => x.WebhookEndpoint).HasForeignKey(x => x.WebhookEndpointId);
        });

        // WebhookDelivery
        modelBuilder.Entity<WebhookDelivery>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.WebhookEndpointId, x.DeliveredAt });
        });

        // IpBlacklist
        modelBuilder.Entity<IpBlacklist>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.IpAddress);
            e.Property(x => x.IpAddress).HasMaxLength(50).IsRequired();
        });

        // SecurityEvent
        modelBuilder.Entity<SecurityEvent>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.IpAddress, x.CreatedAt });
        });

        // GeoBlock
        modelBuilder.Entity<GeoBlock>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.CountryCode, x.TenantId }).IsUnique();
            e.Property(x => x.CountryCode).HasMaxLength(5).IsRequired();
        });
    }
}
