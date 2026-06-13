using CloudPBX.Domain.Entities;

namespace CloudPBX.Application.Interfaces;

public interface IJwtService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
    (bool IsValid, string? UserId) ValidateToken(string token);
    DateTime GetAccessTokenExpiry();
}
