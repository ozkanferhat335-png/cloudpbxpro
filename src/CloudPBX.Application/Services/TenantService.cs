using CloudPBX.Application.DTOs;
using CloudPBX.Application.Interfaces;
using CloudPBX.Domain.Entities;
using CloudPBX.Domain.Interfaces;

namespace CloudPBX.Application.Services;

public class TenantService : ITenantService
{
    private readonly IUnitOfWork _uow;

    public TenantService(IUnitOfWork uow) => _uow = uow;

    public async Task<TenantDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var tenant = await _uow.Tenants.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Tenant {id} not found.");
        return MapToDto(tenant);
    }

    public async Task<TenantDto> GetByDomainAsync(string domain, CancellationToken ct = default)
    {
        var tenant = await _uow.Tenants.GetByDomainAsync(domain, ct)
            ?? throw new KeyNotFoundException($"Tenant with domain '{domain}' not found.");
        return MapToDto(tenant);
    }

    public async Task<IEnumerable<TenantDto>> GetAllAsync(CancellationToken ct = default)
    {
        var tenants = await _uow.Tenants.GetAllAsync(ct);
        return tenants.Select(MapToDto);
    }

    public async Task<IEnumerable<TenantDto>> GetByResellerAsync(Guid resellerId, CancellationToken ct = default)
    {
        var tenants = await _uow.Tenants.GetByResellerAsync(resellerId, ct);
        return tenants.Select(MapToDto);
    }

    public async Task<TenantDto> CreateAsync(CreateTenantRequest request, CancellationToken ct = default)
    {
        if (await _uow.Tenants.DomainExistsAsync(request.Domain, ct))
            throw new InvalidOperationException($"Domain '{request.Domain}' is already in use.");

        var tenant = Tenant.Create(request.Name, request.Domain, request.ResellerId);
        tenant.Update(request.Name, request.Description, request.TimeZone, request.Language, request.Country);
        tenant.SetPlan(request.Plan, 10, 5, 5);

        await _uow.Tenants.AddAsync(tenant, ct);
        await _uow.SaveChangesAsync(ct);
        return MapToDto(tenant);
    }

    public async Task<TenantDto> UpdateAsync(Guid id, UpdateTenantRequest request, CancellationToken ct = default)
    {
        var tenant = await _uow.Tenants.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Tenant {id} not found.");
        tenant.Update(request.Name, request.Description, request.TimeZone, request.Language, request.Country);
        _uow.Tenants.Update(tenant);
        await _uow.SaveChangesAsync(ct);
        return MapToDto(tenant);
    }

    public async Task SetPlanAsync(Guid id, SetTenantPlanRequest request, CancellationToken ct = default)
    {
        var tenant = await _uow.Tenants.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Tenant {id} not found.");
        tenant.SetPlan(request.Plan, request.MaxExtensions, request.MaxConcurrentCalls, request.MaxDids);
        _uow.Tenants.Update(tenant);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task SuspendAsync(Guid id, CancellationToken ct = default)
    {
        var tenant = await _uow.Tenants.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Tenant {id} not found.");
        tenant.Suspend();
        _uow.Tenants.Update(tenant);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task ActivateAsync(Guid id, CancellationToken ct = default)
    {
        var tenant = await _uow.Tenants.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Tenant {id} not found.");
        tenant.Activate();
        _uow.Tenants.Update(tenant);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var tenant = await _uow.Tenants.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Tenant {id} not found.");
        tenant.SoftDelete();
        _uow.Tenants.Update(tenant);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task<TenantStatsDto> GetStatsAsync(Guid id, CancellationToken ct = default)
    {
        var extensions = await _uow.Extensions.GetByTenantAsync(id, ct);
        var activeRegs = await _uow.SipRegistrations.GetActiveCountAsync(id, ct);
        var activeCalls = await _uow.CallRecords.GetConcurrentCallCountAsync(id, ct);
        var dids = await _uow.Dids.GetByTenantAsync(id, ct);
        var queues = await _uow.CallQueues.GetByTenantAsync(id, ct);
        var ivrs = await _uow.IvrMenus.GetByTenantAsync(id, ct);

        var today = DateTime.UtcNow.Date;
        var dailyStats = await _uow.CallRecords.GetDailyStatsAsync(id, today, today.AddDays(1), ct);
        var todayCalls = dailyStats.Values.Sum();

        return new TenantStatsDto(
            extensions.Count(),
            activeRegs,
            todayCalls,
            activeCalls,
            dids.Count(),
            queues.Count(),
            ivrs.Count()
        );
    }

    public async Task SetWebhookAsync(Guid id, string? url, string? secret, CancellationToken ct = default)
    {
        var tenant = await _uow.Tenants.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Tenant {id} not found.");
        tenant.SetWebhook(url, secret);
        _uow.Tenants.Update(tenant);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task EnableAiAsync(Guid id, CancellationToken ct = default)
    {
        var tenant = await _uow.Tenants.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Tenant {id} not found.");
        tenant.EnableAi();
        _uow.Tenants.Update(tenant);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task DisableAiAsync(Guid id, CancellationToken ct = default)
    {
        var tenant = await _uow.Tenants.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Tenant {id} not found.");
        tenant.DisableAi();
        _uow.Tenants.Update(tenant);
        await _uow.SaveChangesAsync(ct);
    }

    private static TenantDto MapToDto(Tenant t) => new(
        t.Id, t.Name, t.Domain, t.Description, t.Status, t.Plan,
        t.MaxExtensions, t.MaxConcurrentCalls, t.MaxDids, t.SipDomain,
        t.TimeZone, t.Language, t.Country, t.ResellerId,
        t.RecordingEnabled, t.AiEnabled, t.CreatedAt, t.SubscriptionEndsAt
    );
}
