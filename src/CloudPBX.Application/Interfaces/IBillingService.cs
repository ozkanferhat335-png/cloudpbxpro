using CloudPBX.Application.DTOs;

namespace CloudPBX.Application.Interfaces;

public interface IBillingService
{
    // Plans
    Task<IEnumerable<BillingPlanDto>> GetPlansAsync(CancellationToken ct = default);
    Task<BillingPlanDto> GetPlanByIdAsync(Guid id, CancellationToken ct = default);
    Task<BillingPlanDto> CreatePlanAsync(CreateBillingPlanRequest request, CancellationToken ct = default);
    Task DeletePlanAsync(Guid id, CancellationToken ct = default);

    // Subscriptions
    Task<SubscriptionDto?> GetActiveSubscriptionAsync(Guid tenantId, CancellationToken ct = default);
    Task<SubscriptionDto> CreateSubscriptionAsync(CreateSubscriptionRequest request, CancellationToken ct = default);
    Task CancelSubscriptionAsync(Guid subscriptionId, CancellationToken ct = default);
    Task RenewSubscriptionAsync(Guid subscriptionId, CancellationToken ct = default);
    Task ProcessDueRenewalsAsync(CancellationToken ct = default);

    // Invoices
    Task<IEnumerable<InvoiceDto>> GetInvoicesAsync(Guid tenantId, CancellationToken ct = default);
    Task<InvoiceDto> GetInvoiceByIdAsync(Guid id, CancellationToken ct = default);
    Task<InvoiceDto> GenerateInvoiceAsync(Guid subscriptionId, CancellationToken ct = default);
    Task PayInvoiceAsync(Guid invoiceId, PayInvoiceRequest request, CancellationToken ct = default);
    Task<BillingOverviewDto> GetOverviewAsync(Guid tenantId, CancellationToken ct = default);

    // Usage
    Task RecordMinuteUsageAsync(Guid tenantId, int minutes, CancellationToken ct = default);
    Task<decimal> CalculateOverageAsync(Guid tenantId, CancellationToken ct = default);
}
