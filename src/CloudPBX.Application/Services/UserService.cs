using CloudPBX.Application.DTOs;
using CloudPBX.Application.Interfaces;
using CloudPBX.Domain.Entities;
using CloudPBX.Domain.Interfaces;

namespace CloudPBX.Application.Services;

public class UserService : IUserService
{
    private readonly IUnitOfWork _uow;
    private readonly IPasswordHasher _passwordHasher;

    public UserService(IUnitOfWork uow, IPasswordHasher passwordHasher)
    {
        _uow = uow;
        _passwordHasher = passwordHasher;
    }

    public async Task<UserDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var user = await _uow.Users.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"User {id} not found.");
        return MapToDto(user);
    }

    public async Task<UserDto> GetByUsernameAsync(string username, CancellationToken ct = default)
    {
        var user = await _uow.Users.GetByUsernameAsync(username, ct)
            ?? throw new KeyNotFoundException($"User '{username}' not found.");
        return MapToDto(user);
    }

    public async Task<IEnumerable<UserDto>> GetByTenantAsync(Guid tenantId, CancellationToken ct = default)
    {
        var users = await _uow.Users.GetByTenantAsync(tenantId, ct);
        return users.Select(MapToDto);
    }

    public async Task<IEnumerable<UserDto>> GetByResellerAsync(Guid resellerId, CancellationToken ct = default)
    {
        var users = await _uow.Users.GetByResellerAsync(resellerId, ct);
        return users.Select(MapToDto);
    }

    public async Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken ct = default)
    {
        if (await _uow.Users.UsernameExistsAsync(request.Username, ct))
            throw new InvalidOperationException($"Username '{request.Username}' is already taken.");
        if (await _uow.Users.EmailExistsAsync(request.Email, ct))
            throw new InvalidOperationException($"Email '{request.Email}' is already registered.");

        var hash = _passwordHasher.Hash(request.Password);
        var user = User.Create(request.Username, request.Email, hash, request.Role,
            request.TenantId, request.ResellerId);
        user.Update(request.FirstName, request.LastName, request.PhoneNumber,
            request.TimeZone, request.Language);

        await _uow.Users.AddAsync(user, ct);
        await _uow.SaveChangesAsync(ct);
        return MapToDto(user);
    }

    public async Task<UserDto> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken ct = default)
    {
        var user = await _uow.Users.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"User {id} not found.");
        user.Update(request.FirstName, request.LastName, request.PhoneNumber,
            request.TimeZone, request.Language);
        _uow.Users.Update(user);
        await _uow.SaveChangesAsync(ct);
        return MapToDto(user);
    }

    public async Task ChangePasswordAsync(Guid id, ChangePasswordRequest request, CancellationToken ct = default)
    {
        var user = await _uow.Users.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"User {id} not found.");
        if (!_passwordHasher.Verify(request.CurrentPassword, user.PasswordHash))
            throw new UnauthorizedAccessException("Current password is incorrect.");
        user.UpdatePassword(_passwordHasher.Hash(request.NewPassword));
        _uow.Users.Update(user);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task SuspendAsync(Guid id, CancellationToken ct = default)
    {
        var user = await _uow.Users.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"User {id} not found.");
        user.Suspend();
        _uow.Users.Update(user);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task ActivateAsync(Guid id, CancellationToken ct = default)
    {
        var user = await _uow.Users.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"User {id} not found.");
        user.Activate();
        _uow.Users.Update(user);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var user = await _uow.Users.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"User {id} not found.");
        user.SoftDelete();
        _uow.Users.Update(user);
        await _uow.SaveChangesAsync(ct);
    }

    private static UserDto MapToDto(User u) => new(
        u.Id, u.Username, u.Email, u.FirstName, u.LastName, u.FullName,
        u.Role, u.Status, u.TenantId, u.ResellerId, u.PhoneNumber,
        u.AvatarUrl, u.TimeZone, u.Language, u.LastLoginAt,
        u.TwoFactorEnabled, u.CreatedAt
    );
}
