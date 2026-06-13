using CloudPBX.Application.DTOs;

namespace CloudPBX.Application.Interfaces;

public interface IUserService
{
    Task<UserDto> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<UserDto> GetByUsernameAsync(string username, CancellationToken ct = default);
    Task<IEnumerable<UserDto>> GetByTenantAsync(Guid tenantId, CancellationToken ct = default);
    Task<IEnumerable<UserDto>> GetByResellerAsync(Guid resellerId, CancellationToken ct = default);
    Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken ct = default);
    Task<UserDto> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken ct = default);
    Task ChangePasswordAsync(Guid id, ChangePasswordRequest request, CancellationToken ct = default);
    Task SuspendAsync(Guid id, CancellationToken ct = default);
    Task ActivateAsync(Guid id, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
