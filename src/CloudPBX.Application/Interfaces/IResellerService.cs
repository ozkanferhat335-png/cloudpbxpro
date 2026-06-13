using CloudPBX.Application.DTOs;

namespace CloudPBX.Application.Interfaces;

public interface IResellerService
{
    Task<ResellerDto> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<ResellerDto>> GetAllAsync(CancellationToken ct = default);
    Task<ResellerDto> CreateAsync(CreateResellerRequest request, CancellationToken ct = default);
    Task<ResellerDto> UpdateAsync(Guid id, UpdateResellerRequest request, CancellationToken ct = default);
    Task SuspendAsync(Guid id, CancellationToken ct = default);
    Task ActivateAsync(Guid id, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task<string> RegenerateApiKeyAsync(Guid id, CancellationToken ct = default);
    Task<ResellerStatsDto> GetStatsAsync(Guid id, CancellationToken ct = default);
    Task SetWhiteLabelAsync(Guid id, bool enabled, string? domain, CancellationToken ct = default);
}
