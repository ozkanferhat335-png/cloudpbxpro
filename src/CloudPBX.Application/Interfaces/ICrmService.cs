using CloudPBX.Application.DTOs;

namespace CloudPBX.Application.Interfaces;

public interface ICrmService
{
    Task<CrmLookupResult> LookupContactAsync(CrmLookupRequest request, CancellationToken ct = default);
    Task LogCallAsync(Guid tenantId, CrmCallLogRequest request, CancellationToken ct = default);
    Task<IEnumerable<CrmIntegrationDto>> GetIntegrationsAsync(Guid tenantId, CancellationToken ct = default);
    Task<CrmIntegrationDto> CreateIntegrationAsync(Guid tenantId, CreateCrmIntegrationRequest request, CancellationToken ct = default);
    Task DeleteIntegrationAsync(Guid id, CancellationToken ct = default);
    Task<bool> TestConnectionAsync(Guid integrationId, CancellationToken ct = default);
}
