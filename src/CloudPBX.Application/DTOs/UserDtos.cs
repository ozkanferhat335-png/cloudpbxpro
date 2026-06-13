using CloudPBX.Domain.Enums;

namespace CloudPBX.Application.DTOs;

public record UserDto(
    Guid Id,
    string Username,
    string Email,
    string? FirstName,
    string? LastName,
    string FullName,
    UserRole Role,
    UserStatus Status,
    Guid? TenantId,
    Guid? ResellerId,
    string? PhoneNumber,
    string? AvatarUrl,
    string? TimeZone,
    string? Language,
    DateTime? LastLoginAt,
    bool TwoFactorEnabled,
    DateTime CreatedAt
);

public record CreateUserRequest(
    string Username,
    string Email,
    string Password,
    string? FirstName,
    string? LastName,
    UserRole Role,
    Guid? TenantId,
    Guid? ResellerId,
    string? PhoneNumber,
    string? TimeZone = "UTC",
    string? Language = "en"
);

public record UpdateUserRequest(
    string? FirstName,
    string? LastName,
    string? PhoneNumber,
    string? AvatarUrl,
    string? TimeZone,
    string? Language
);

public record ChangePasswordRequest(
    string CurrentPassword,
    string NewPassword
);

public record LoginRequest(
    string Username,
    string Password,
    string? TwoFactorCode
);

public record LoginResponse(
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresAt,
    UserDto User
);

public record RefreshTokenRequest(string RefreshToken);

public record ForgotPasswordRequest(string Email);

public record ResetPasswordRequest(
    string Token,
    string NewPassword
);
