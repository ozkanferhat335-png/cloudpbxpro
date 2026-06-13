using CloudPBX.Application.DTOs;
using CloudPBX.Application.Interfaces;
using CloudPBX.Domain.Entities;
using CloudPBX.Domain.Enums;
using CloudPBX.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace CloudPBX.BillingEngine.Services;

public class BillingService : IBillingService
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<BillingService> _logger;

    public BillingService(IUnitOfWork uow, ILogger<BillingService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    // ─── Plans ───────────────────────────────────────────────────────────────

    public async Task<IEnumerable<BillingPlanDto>> GetPlansAsync(CancellationToken ct = default)
    {
        var plans = await _uow.BillingPlans.GetActivePublicAsync(ct);
        return plans.Select(MapPlanToDto);
    }

    public async Task<BillingPlanDto> GetPlanByIdAsync(Guid id, CancellationToken ct = default)
    {
        var plan = await _uow.BillingPlans.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Billing plan {id} not found.");
        return MapPlanToDto(plan);
    }

    public async Task<BillingPlanDto> CreatePlanAsync(CreateBillingPlanRequest request, CancellationToken ct = default)
    {
        var plan = BillingPlan.Create(request.Name, request.Type, request.BasePrice);
        plan.Update(request.Name, request.Description, request.BasePrice, request.PricePerUser,
            request.PricePerMinute, request.IncludedMinutes, request.MaxExtensions, request.MaxConcurrentCalls);
        await _uow.BillingPlans.AddAsync(plan, ct);
        await _uow.SaveChangesAsync(ct);
        return MapPlanToDto(plan);
    }

    public async Task DeletePlanAsync(Guid id, CancellationToken ct = default)
    {
        var plan = await _uow.BillingPlans.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Billing plan {id} not found.");
        plan.Deactivate();
        _uow.BillingPlans.Update(plan);
        await _uow.SaveChangesAsync(ct);
    }

    // ─── Subscriptions ───────────────────────────────────────────────────────

    public async Task<SubscriptionDto?> GetActiveSubscriptionAsync(Guid tenantId, CancellationToken ct = default)
    {
        var sub = await _uow.Subscriptions.GetActiveByTenantAsync(tenantId, ct);
        return sub is null ? null : MapSubToDto(sub);
    }

    public async Task<SubscriptionDto> CreateSubscriptionAsync(CreateSubscriptionRequest request, CancellationToken ct = default)
    {
        var plan = await _uow.BillingPlans.GetByIdAsync(request.BillingPlanId, ct)
            ?? throw new KeyNotFoundException($"Billing plan {request.BillingPlanId} not found.");

        // Cancel existing subscription
        var existing = await _uow.Subscriptions.GetActiveByTenantAsync(request.TenantId, ct);
        if (existing is not null)
        {
            existing.Cancel();
            _uow.Subscriptions.Update(existing);
        }

        var sub = Subscription.Create(request.TenantId, plan.Id, plan.BasePrice, DateTime.UtcNow);
        await _uow.Subscriptions.AddAsync(sub, ct);

        // Update tenant plan limits
        var tenant = await _uow.Tenants.GetByIdAsync(request.TenantId, ct);
        if (tenant is not null)
        {
            tenant.SetPlan(TenantPlan.Custom, plan.MaxExtensions, plan.MaxConcurrentCalls, plan.MaxDids);
            tenant.SetSubscriptionEnd(DateTime.UtcNow.AddMonths(1));
            _uow.Tenants.Update(tenant);
        }

        await _uow.SaveChangesAsync(ct);
        _logger.LogInformation("Subscription created for tenant {TenantId} with plan {PlanId}", request.TenantId, plan.Id);
        return MapSubToDto(sub);
    }

    public async Task CancelSubscriptionAsync(Guid subscriptionId, CancellationToken ct = default)
    {
        var sub = await _uow.Subscriptions.GetByIdAsync(subscriptionId, ct)
            ?? throw new KeyNotFoundException($"Subscription {subscriptionId} not found.");
        sub.Cancel();
        _uow.Subscriptions.Update(sub);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task RenewSubscriptionAsync(Guid subscriptionId, CancellationToken ct = default)
    {
        var sub = await _uow.Subscriptions.GetByIdAsync(subscriptionId, ct)
            ?? throw new KeyNotFoundException($"Subscription {subscriptionId} not found.");
        sub.Renew();
        _uow.Subscriptions.Update(sub);

        // Generate invoice
        await GenerateInvoiceAsync(subscriptionId, ct);
        await _uow.SaveChangesAsync(ct);
        _logger.LogInformation("Subscription {SubId} renewed", subscriptionId);
    }

    public async Task ProcessDueRenewalsAsync(CancellationToken ct = default)
    {
        var due = await _uow.Subscriptions.GetDueForRenewalAsync(DateTime.UtcNow, ct);
        foreach (var sub in due)
        {
            try
            {
                await RenewSubscriptionAsync(sub.Id, ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to renew subscription {SubId}", sub.Id);
            }
        }
    }

    // ─── Invoices ────────────────────────────────────────────────────────────

    public async Task<IEnumerable<InvoiceDto>> GetInvoicesAsync(Guid tenantId, CancellationToken ct = default)
    {
        var invoices = await _uow.Invoices.GetByTenantAsync(tenantId, ct);
        return invoices.Select(MapInvoiceToDto);
    }

    public async Task<InvoiceDto> GetInvoiceByIdAsync(Guid id, CancellationToken ct = default)
    {
        var invoice = await _uow.Invoices.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Invoice {id} not found.");
        return MapInvoiceToDto(invoice);
    }

    public async Task<InvoiceDto> GenerateInvoiceAsync(Guid subscriptionId, CancellationToken ct = default)
    {
        var sub = await _uow.Subscriptions.GetByIdAsync(subscriptionId, ct)
            ?? throw new KeyNotFoundException($"Subscription {subscriptionId} not found.");

        var invoiceNumber = await _uow.Invoices.GenerateInvoiceNumberAsync(ct);
        var taxRate = 0.18m; // 18% VAT
        var subTotal = sub.Amount + sub.OverageAmount;
        var tax = subTotal * taxRate;

        var invoice = Invoice.Create(sub.TenantId, subscriptionId, invoiceNumber, subTotal, tax);
        invoice.Send();
        await _uow.Invoices.AddAsync(invoice, ct);
        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("Invoice {InvNum} generated for subscription {SubId}", invoiceNumber, subscriptionId);
        return MapInvoiceToDto(invoice);
    }

    public async Task PayInvoiceAsync(Guid invoiceId, PayInvoiceRequest request, CancellationToken ct = default)
    {
        var invoice = await _uow.Invoices.GetByIdAsync(invoiceId, ct)
            ?? throw new KeyNotFoundException($"Invoice {invoiceId} not found.");

        if (invoice.Status == InvoiceStatus.Paid)
            throw new InvalidOperationException("Invoice is already paid.");

        invoice.MarkPaid(request.PaymentMethod, request.PaymentReference);
        _uow.Invoices.Update(invoice);
        await _uow.SaveChangesAsync(ct);
        _logger.LogInformation("Invoice {InvId} paid via {Method}", invoiceId, request.PaymentMethod);
    }

    public async Task<BillingOverviewDto> GetOverviewAsync(Guid tenantId, CancellationToken ct = default)
    {
        var sub = await _uow.Subscriptions.GetActiveByTenantAsync(tenantId, ct);
        var invoices = (await _uow.Invoices.GetByTenantAsync(tenantId, ct)).ToList();

        var totalPaid = invoices.Where(i => i.Status == InvoiceStatus.Paid).Sum(i => i.TotalAmount);
        var outstanding = invoices.Where(i => i.Status == InvoiceStatus.Sent || i.Status == InvoiceStatus.Overdue).Sum(i => i.TotalAmount);

        return new BillingOverviewDto(
            sub is null ? null : MapSubToDto(sub),
            invoices.Take(10).Select(MapInvoiceToDto),
            totalPaid,
            outstanding,
            sub?.MinuteUsage ?? 0
        );
    }

    public async Task RecordMinuteUsageAsync(Guid tenantId, int minutes, CancellationToken ct = default)
    {
        var sub = await _uow.Subscriptions.GetActiveByTenantAsync(tenantId, ct);
        if (sub is null) return;
        sub.AddMinuteUsage(minutes);
        _uow.Subscriptions.Update(sub);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task<decimal> CalculateOverageAsync(Guid tenantId, CancellationToken ct = default)
    {
        var sub = await _uow.Subscriptions.GetActiveByTenantAsync(tenantId, ct);
        if (sub?.BillingPlan is null) return 0;

        var overageMinutes = Math.Max(0, sub.MinuteUsage - sub.BillingPlan.IncludedMinutes);
        return overageMinutes * sub.BillingPlan.PricePerMinute;
    }

    // ─── Mappers ─────────────────────────────────────────────────────────────

    private static BillingPlanDto MapPlanToDto(BillingPlan p) => new(
        p.Id, p.Name, p.Description, p.Type, p.BasePrice, p.PricePerUser,
        p.PricePerMinute, p.IncludedMinutes, p.MaxExtensions, p.MaxConcurrentCalls,
        p.MaxDids, p.RecordingIncluded, p.AiIncluded, p.IsActive, p.IsPublic,
        p.Currency, p.StorageGb
    );

    private static SubscriptionDto MapSubToDto(Subscription s) => new(
        s.Id, s.TenantId, s.BillingPlanId, s.BillingPlan?.Name ?? string.Empty,
        s.Status, s.StartDate, s.EndDate, s.NextBillingDate, s.Amount,
        s.Currency, s.AutoRenew, s.UserCount, s.MinuteUsage, s.OverageAmount
    );

    private static InvoiceDto MapInvoiceToDto(Invoice i) => new(
        i.Id, i.TenantId, i.SubscriptionId, i.InvoiceNumber, i.Status,
        i.IssuedAt, i.DueDate, i.PaidAt, i.SubTotal, i.TaxAmount, i.TotalAmount,
        i.Currency, i.Notes, i.PaymentMethod,
        i.Items.Select(item => new InvoiceItemDto(item.Id, item.Description, item.Quantity, item.UnitPrice, item.Total))
    );
}
