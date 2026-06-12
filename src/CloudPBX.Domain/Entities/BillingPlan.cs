using CloudPBX.Domain.Enums;

namespace CloudPBX.Domain.Entities;

public class BillingPlan : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public BillingPlanType Type { get; private set; } = BillingPlanType.Monthly;
    public decimal BasePrice { get; private set; }
    public decimal PricePerUser { get; private set; }
    public decimal PricePerMinute { get; private set; }
    public int IncludedMinutes { get; private set; }
    public int MaxExtensions { get; private set; }
    public int MaxConcurrentCalls { get; private set; }
    public int MaxDids { get; private set; }
    public bool RecordingIncluded { get; private set; }
    public bool AiIncluded { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool IsPublic { get; private set; } = true;
    public string? Currency { get; private set; } = "USD";
    public int StorageGb { get; private set; } = 10;

    private BillingPlan() { }

    public static BillingPlan Create(string name, BillingPlanType type, decimal basePrice)
    {
        return new BillingPlan
        {
            Id = Guid.NewGuid(),
            Name = name,
            Type = type,
            BasePrice = basePrice,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Update(string name, string? description, decimal basePrice, decimal pricePerUser,
        decimal pricePerMinute, int includedMinutes, int maxExtensions, int maxConcurrentCalls)
    {
        Name = name;
        Description = description;
        BasePrice = basePrice;
        PricePerUser = pricePerUser;
        PricePerMinute = pricePerMinute;
        IncludedMinutes = includedMinutes;
        MaxExtensions = maxExtensions;
        MaxConcurrentCalls = maxConcurrentCalls;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
}

public class Subscription : TenantEntity
{
    public Guid BillingPlanId { get; private set; }
    public SubscriptionStatus Status { get; private set; } = SubscriptionStatus.Active;
    public DateTime StartDate { get; private set; }
    public DateTime? EndDate { get; private set; }
    public DateTime NextBillingDate { get; private set; }
    public decimal Amount { get; private set; }
    public string? Currency { get; private set; } = "USD";
    public bool AutoRenew { get; private set; } = true;
    public int UserCount { get; private set; }
    public int MinuteUsage { get; private set; }
    public decimal OverageAmount { get; private set; }

    public BillingPlan? BillingPlan { get; private set; }
    public ICollection<Invoice> Invoices { get; private set; } = new List<Invoice>();

    private Subscription() { }

    public static Subscription Create(Guid tenantId, Guid planId, decimal amount, DateTime startDate)
    {
        var sub = new Subscription
        {
            Id = Guid.NewGuid(),
            BillingPlanId = planId,
            Amount = amount,
            StartDate = startDate,
            NextBillingDate = startDate.AddMonths(1),
            CreatedAt = DateTime.UtcNow
        };
        sub.SetTenant(tenantId);
        return sub;
    }

    public void Cancel() { Status = SubscriptionStatus.Cancelled; EndDate = DateTime.UtcNow; AutoRenew = false; }
    public void Suspend() => Status = SubscriptionStatus.Suspended;
    public void Renew() { Status = SubscriptionStatus.Active; NextBillingDate = NextBillingDate.AddMonths(1); }
    public void AddMinuteUsage(int minutes) => MinuteUsage += minutes;
    public void SetOverage(decimal amount) => OverageAmount = amount;
}

public class Invoice : TenantEntity
{
    public Guid SubscriptionId { get; private set; }
    public string InvoiceNumber { get; private set; } = string.Empty;
    public InvoiceStatus Status { get; private set; } = InvoiceStatus.Draft;
    public DateTime IssuedAt { get; private set; }
    public DateTime DueDate { get; private set; }
    public DateTime? PaidAt { get; private set; }
    public decimal SubTotal { get; private set; }
    public decimal TaxAmount { get; private set; }
    public decimal TotalAmount { get; private set; }
    public string? Currency { get; private set; } = "USD";
    public string? Notes { get; private set; }
    public string? PaymentMethod { get; private set; }
    public string? PaymentReference { get; private set; }

    public Subscription? Subscription { get; private set; }
    public ICollection<InvoiceItem> Items { get; private set; } = new List<InvoiceItem>();

    private Invoice() { }

    public static Invoice Create(Guid tenantId, Guid subscriptionId, string invoiceNumber, decimal subTotal, decimal tax)
    {
        var inv = new Invoice
        {
            Id = Guid.NewGuid(),
            SubscriptionId = subscriptionId,
            InvoiceNumber = invoiceNumber,
            SubTotal = subTotal,
            TaxAmount = tax,
            TotalAmount = subTotal + tax,
            IssuedAt = DateTime.UtcNow,
            DueDate = DateTime.UtcNow.AddDays(30),
            CreatedAt = DateTime.UtcNow
        };
        inv.SetTenant(tenantId);
        return inv;
    }

    public void MarkPaid(string? method, string? reference)
    {
        Status = InvoiceStatus.Paid;
        PaidAt = DateTime.UtcNow;
        PaymentMethod = method;
        PaymentReference = reference;
    }

    public void Send() => Status = InvoiceStatus.Sent;
    public void Void() => Status = InvoiceStatus.Voided;
}

public class InvoiceItem : TenantEntity
{
    public Guid InvoiceId { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public decimal Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal Total { get; private set; }

    public Invoice? Invoice { get; private set; }

    private InvoiceItem() { }

    public static InvoiceItem Create(Guid tenantId, Guid invoiceId, string description, decimal quantity, decimal unitPrice)
    {
        var item = new InvoiceItem
        {
            Id = Guid.NewGuid(),
            InvoiceId = invoiceId,
            Description = description,
            Quantity = quantity,
            UnitPrice = unitPrice,
            Total = quantity * unitPrice,
            CreatedAt = DateTime.UtcNow
        };
        item.SetTenant(tenantId);
        return item;
    }
}
