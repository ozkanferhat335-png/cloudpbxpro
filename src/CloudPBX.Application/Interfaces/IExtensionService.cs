using CloudPBX.Application.DTOs;

namespace CloudPBX.Application.Interfaces;

public interface IExtensionService
{
    Task<ExtensionDto> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<ExtensionDto> GetByNumberAsync(Guid tenantId, string number, CancellationToken ct = default);
    Task<IEnumerable<ExtensionDto>> GetByTenantAsync(Guid tenantId, CancellationToken ct = default);
    Task<ExtensionDto> CreateAsync(Guid tenantId, CreateExtensionRequest request, CancellationToken ct = default);
    Task<ExtensionDto> UpdateAsync(Guid id, UpdateExtensionRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task SuspendAsync(Guid id, CancellationToken ct = default);
    Task ActivateAsync(Guid id, CancellationToken ct = default);
    Task SetCallForwardAsync(Guid id, SetCallForwardRequest request, CancellationToken ct = default);
    Task SetDoNotDisturbAsync(Guid id, bool enabled, CancellationToken ct = default);
    Task SetVoicemailAsync(Guid id, SetVoicemailRequest request, CancellationToken ct = default);
    Task SetRecordingAsync(Guid id, bool enabled, CancellationToken ct = default);
    Task ChangePasswordAsync(Guid id, string newPassword, CancellationToken ct = default);
    Task<IEnumerable<ExtensionRegistrationDto>> GetRegistrationsAsync(Guid extensionId, CancellationToken ct = default);
}
