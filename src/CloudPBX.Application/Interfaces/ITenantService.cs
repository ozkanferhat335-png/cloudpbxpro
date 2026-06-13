using CloudPBX.Application.DTOs;

namespace CloudPBX.Application.Interfaces;

public interface ITenantService
{
    Task<TenantDto> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<TenantDto> GetByDomainAsync(string domain, CancellationToken ct = default);
    Task<IEnumerable<TenantDto>> GetAllAsync(CancellationToken ct = default);
    Task<IEnumerable<TenantDto>> GetByResellerAsync(Guid resellerId, CancellationToken ct = default);
    Task<TenantDto> CreateAsync(CreateTenantRequest request, CancellationToken ct = default);
    Task<TenantDto> UpdateAsync(Guid id, UpdateTenantRequest request, CancellationToken ct = default);
    Task SetPlanAsync(Guid id, SetTenantPlanRequest request, CancellationToken ct = default);
    Task SuspendAsync(Guid id, CancellationToken ct = default);
    Task ActivateAsync(Guid id, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task<TenantStatsDto> GetStatsAsync(Guid id, CancellationToken ct = default);
    Task SetWebhookAsync(Guid id, string? url, string? secret, CancellationToken ct = default);
    Task EnableAiAsync(Guid id, CancellationToken ct = default);
    Task DisableAiAsync(Guid id, CancellationToken ct = default);
}
