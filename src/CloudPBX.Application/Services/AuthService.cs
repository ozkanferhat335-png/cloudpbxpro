using CloudPBX.Application.DTOs;
using CloudPBX.Application.Interfaces;
using CloudPBX.Domain.Enums;
using CloudPBX.Domain.Interfaces;

namespace CloudPBX.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _uow;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtService _jwtService;

    public AuthService(IUnitOfWork uow, IPasswordHasher passwordHasher, IJwtService jwtService)
    {
        _uow = uow;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var user = await _uow.Users.GetByUsernameAsync(request.Username, ct)
            ?? await _uow.Users.GetByEmailAsync(request.Username, ct)
            ?? throw new UnauthorizedAccessException("Invalid credentials.");

        if (user.IsLocked())
            throw new UnauthorizedAccessException("Account is temporarily locked due to too many failed attempts.");

        if (user.Status == UserStatus.Suspended)
            throw new UnauthorizedAccessException("Account is suspended.");

        if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            user.RecordFailedLogin();
            _uow.Users.Update(user);
            await _uow.SaveChangesAsync(ct);
            throw new UnauthorizedAccessException("Invalid credentials.");
        }

        if (user.TwoFactorEnabled && string.IsNullOrEmpty(request.TwoFactorCode))
            throw new InvalidOperationException("Two-factor authentication code required.");

        var accessToken = _jwtService.GenerateAccessToken(user);
        var refreshToken = _jwtService.GenerateRefreshToken();
        var expiry = _jwtService.GetAccessTokenExpiry();

        user.RecordLogin(string.Empty);
        user.SetRefreshToken(refreshToken, DateTime.UtcNow.AddDays(30));
        _uow.Users.Update(user);
        await _uow.SaveChangesAsync(ct);

        var userDto = new UserDto(
            user.Id, user.Username, user.Email, user.FirstName, user.LastName,
            user.FullName, user.Role, user.Status, user.TenantId, user.ResellerId,
            user.PhoneNumber, user.AvatarUrl, user.TimeZone, user.Language,
            user.LastLoginAt, user.TwoFactorEnabled, user.CreatedAt
        );

        return new LoginResponse(accessToken, refreshToken, expiry, userDto);
    }

    public async Task<LoginResponse> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken ct = default)
    {
        var user = await _uow.Users.GetByRefreshTokenAsync(request.RefreshToken, ct)
            ?? throw new UnauthorizedAccessException("Invalid or expired refresh token.");

        if (user.RefreshTokenExpiry < DateTime.UtcNow)
            throw new UnauthorizedAccessException("Refresh token has expired.");

        var accessToken = _jwtService.GenerateAccessToken(user);
        var refreshToken = _jwtService.GenerateRefreshToken();
        var expiry = _jwtService.GetAccessTokenExpiry();

        user.SetRefreshToken(refreshToken, DateTime.UtcNow.AddDays(30));
        _uow.Users.Update(user);
        await _uow.SaveChangesAsync(ct);

        var userDto = new UserDto(
            user.Id, user.Username, user.Email, user.FirstName, user.LastName,
            user.FullName, user.Role, user.Status, user.TenantId, user.ResellerId,
            user.PhoneNumber, user.AvatarUrl, user.TimeZone, user.Language,
            user.LastLoginAt, user.TwoFactorEnabled, user.CreatedAt
        );

        return new LoginResponse(accessToken, refreshToken, expiry, userDto);
    }

    public async Task LogoutAsync(string userId, CancellationToken ct = default)
    {
        if (!Guid.TryParse(userId, out var id)) return;
        var user = await _uow.Users.GetByIdAsync(id, ct);
        if (user is null) return;
        user.SetRefreshToken(string.Empty, DateTime.UtcNow);
        _uow.Users.Update(user);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken ct = default)
    {
        var user = await _uow.Users.GetByEmailAsync(request.Email, ct);
        if (user is null) return; // Don't reveal if email exists

        var token = Guid.NewGuid().ToString("N");
        user.SetPasswordResetToken(token);
        _uow.Users.Update(user);
        await _uow.SaveChangesAsync(ct);
        // TODO: Send email with reset link
    }

    public async Task ResetPasswordAsync(ResetPasswordRequest request, CancellationToken ct = default)
    {
        var user = await _uow.Users.FirstOrDefaultAsync(
            u => u.PasswordResetToken == request.Token && u.PasswordResetExpiry > DateTime.UtcNow, ct)
            ?? throw new InvalidOperationException("Invalid or expired reset token.");

        user.UpdatePassword(_passwordHasher.Hash(request.NewPassword));
        _uow.Users.Update(user);
        await _uow.SaveChangesAsync(ct);
    }

    public Task<bool> ValidateTokenAsync(string token, CancellationToken ct = default)
    {
        var (isValid, _) = _jwtService.ValidateToken(token);
        return Task.FromResult(isValid);
    }

    public Task EnableTwoFactorAsync(string userId, CancellationToken ct = default)
        => Task.CompletedTask; // Implemented via GenerateTwoFactorSecretAsync

    public Task<string> GenerateTwoFactorSecretAsync(string userId, CancellationToken ct = default)
    {
        // Generate TOTP secret
        var secret = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
        return Task.FromResult(secret);
    }
}
