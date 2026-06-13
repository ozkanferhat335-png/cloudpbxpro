using CloudPBX.Application.DTOs;
using CloudPBX.Application.Interfaces;
using CloudPBX.Domain.Entities;
using CloudPBX.Domain.Interfaces;

namespace CloudPBX.Application.Services;

public class ResellerService : IResellerService
{
    private readonly IUnitOfWork _uow;

    public ResellerService(IUnitOfWork uow) => _uow = uow;

    public async Task<ResellerDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var reseller = await _uow.Resellers.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Reseller {id} not found.");
        var tenantCount = await _uow.Tenants.CountAsync(t => t.ResellerId == id, ct);
        return MapToDto(reseller, tenantCount);
    }

    public async Task<IEnumerable<ResellerDto>> GetAllAsync(CancellationToken ct = default)
    {
        var resellers = await _uow.Resellers.GetAllAsync(ct);
        var result = new List<ResellerDto>();
        foreach (var r in resellers)
        {
            var count = await _uow.Tenants.CountAsync(t => t.ResellerId == r.Id, ct);
            result.Add(MapToDto(r, count));
        }
        return result;
    }

    public async Task<ResellerDto> CreateAsync(CreateResellerRequest request, CancellationToken ct = default)
    {
        var reseller = Reseller.Create(request.Name, request.ContactEmail);
        reseller.Update(request.Name, request.Description, request.ContactEmail,
            request.ContactPhone, request.Website);
        reseller.SetCommission(request.CommissionRate);

        await _uow.Resellers.AddAsync(reseller, ct);
        await _uow.SaveChangesAsync(ct);
        return MapToDto(reseller, 0);
    }

    public async Task<ResellerDto> UpdateAsync(Guid id, UpdateResellerRequest request, CancellationToken ct = default)
    {
        var reseller = await _uow.Resellers.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Reseller {id} not found.");
        reseller.Update(request.Name, request.Description, request.ContactEmail,
            request.ContactPhone, request.Website);
        _uow.Resellers.Update(reseller);
        await _uow.SaveChangesAsync(ct);
        var count = await _uow.Tenants.CountAsync(t => t.ResellerId == id, ct);
        return MapToDto(reseller, count);
    }

    public async Task SuspendAsync(Guid id, CancellationToken ct = default)
    {
        var reseller = await _uow.Resellers.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Reseller {id} not found.");
        reseller.Suspend();
        _uow.Resellers.Update(reseller);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task ActivateAsync(Guid id, CancellationToken ct = default)
    {
        var reseller = await _uow.Resellers.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Reseller {id} not found.");
        reseller.Activate();
        _uow.Resellers.Update(reseller);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var reseller = await _uow.Resellers.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Reseller {id} not found.");
        reseller.SoftDelete();
        _uow.Resellers.Update(reseller);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task<string> RegenerateApiKeyAsync(Guid id, CancellationToken ct = default)
    {
        var reseller = await _uow.Resellers.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Reseller {id} not found.");
        reseller.RegenerateApiKey();
        _uow.Resellers.Update(reseller);
        await _uow.SaveChangesAsync(ct);
        return reseller.ApiKey!;
    }

    public async Task<ResellerStatsDto> GetStatsAsync(Guid id, CancellationToken ct = default)
    {
        var tenants = await _uow.Tenants.GetByResellerAsync(id, ct);
        var list = tenants.ToList();
        return new ResellerStatsDto(
            list.Count,
            list.Count(t => t.Status == Domain.Enums.TenantStatus.Active),
            list.Count(t => t.Status == Domain.Enums.TenantStatus.Suspended),
            0m, 0m // Revenue calculated from billing engine
        );
    }

    public async Task SetWhiteLabelAsync(Guid id, bool enabled, string? domain, CancellationToken ct = default)
    {
        var reseller = await _uow.Resellers.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Reseller {id} not found.");
        reseller.SetWhiteLabel(enabled, domain);
        _uow.Resellers.Update(reseller);
        await _uow.SaveChangesAsync(ct);
    }

    private static ResellerDto MapToDto(Reseller r, int tenantCount) => new(
        r.Id, r.Name, r.Description, r.ContactEmail, r.ContactPhone,
        r.Website, r.LogoUrl, r.Status, r.MaxTenants, r.CommissionRate,
        r.BillingEmail, r.Country, r.ApiKey, r.WhiteLabelDomain,
        r.WhiteLabelEnabled, tenantCount, r.CreatedAt
    );
}
