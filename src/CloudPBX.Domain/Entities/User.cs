using CloudPBX.Domain.Enums;

namespace CloudPBX.Domain.Entities;

public class User : BaseEntity
{
    public string Username { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string? FirstName { get; private set; }
    public string? LastName { get; private set; }
    public UserRole Role { get; private set; } = UserRole.Agent;
    public UserStatus Status { get; private set; } = UserStatus.Active;
    public Guid? TenantId { get; private set; }
    public Guid? ResellerId { get; private set; }
    public string? PhoneNumber { get; private set; }
    public string? AvatarUrl { get; private set; }
    public string? TimeZone { get; private set; } = "UTC";
    public string? Language { get; private set; } = "en";
    public DateTime? LastLoginAt { get; private set; }
    public string? LastLoginIp { get; private set; }
    public bool TwoFactorEnabled { get; private set; } = false;
    public string? TwoFactorSecret { get; private set; }
    public string? RefreshToken { get; private set; }
    public DateTime? RefreshTokenExpiry { get; private set; }
    public int FailedLoginAttempts { get; private set; } = 0;
    public DateTime? LockedUntil { get; private set; }
    public string? PasswordResetToken { get; private set; }
    public DateTime? PasswordResetExpiry { get; private set; }

    private User() { }

    public static User Create(string username, string email, string passwordHash, UserRole role, Guid? tenantId = null, Guid? resellerId = null)
    {
        if (string.IsNullOrWhiteSpace(username)) throw new ArgumentException("Username is required.");
        if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Email is required.");

        return new User
        {
            Id = Guid.NewGuid(),
            Username = username.ToLowerInvariant(),
            Email = email.ToLowerInvariant(),
            PasswordHash = passwordHash,
            Role = role,
            TenantId = tenantId,
            ResellerId = resellerId,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Update(string? firstName, string? lastName, string? phoneNumber, string? timeZone, string? language)
    {
        FirstName = firstName;
        LastName = lastName;
        PhoneNumber = phoneNumber;
        TimeZone = timeZone;
        Language = language;
        UpdatedAt = DateTime.UtcNow;
    }

    public void RecordLogin(string ip)
    {
        LastLoginAt = DateTime.UtcNow;
        LastLoginIp = ip;
        FailedLoginAttempts = 0;
        LockedUntil = null;
    }

    public void RecordFailedLogin()
    {
        FailedLoginAttempts++;
        if (FailedLoginAttempts >= 5)
            LockedUntil = DateTime.UtcNow.AddMinutes(30);
    }

    public bool IsLocked() => LockedUntil.HasValue && LockedUntil.Value > DateTime.UtcNow;

    public void SetRefreshToken(string token, DateTime expiry)
    {
        RefreshToken = token;
        RefreshTokenExpiry = expiry;
    }

    public void SetPasswordResetToken(string token)
    {
        PasswordResetToken = token;
        PasswordResetExpiry = DateTime.UtcNow.AddHours(24);
    }

    public void UpdatePassword(string hash)
    {
        PasswordHash = hash;
        PasswordResetToken = null;
        PasswordResetExpiry = null;
        UpdatedAt = DateTime.UtcNow;
    }

    public void EnableTwoFactor(string secret) { TwoFactorEnabled = true; TwoFactorSecret = secret; }
    public void DisableTwoFactor() { TwoFactorEnabled = false; TwoFactorSecret = null; }
    public void Suspend() => Status = UserStatus.Suspended;
    public void Activate() => Status = UserStatus.Active;
    public string FullName => $"{FirstName} {LastName}".Trim();
}
