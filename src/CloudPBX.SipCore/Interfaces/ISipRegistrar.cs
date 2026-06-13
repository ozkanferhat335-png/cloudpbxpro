namespace CloudPBX.SipCore.Interfaces;

public interface ISipRegistrar
{
    Task<RegistrationResult> RegisterAsync(RegistrationRequest request, CancellationToken ct = default);
    Task<bool> DeregisterAsync(string username, string callId, CancellationToken ct = default);
    Task<RegistrationInfo?> GetRegistrationAsync(string username, CancellationToken ct = default);
    Task CleanupExpiredRegistrationsAsync(CancellationToken ct = default);
    Task<IEnumerable<RegistrationInfo>> GetAllRegistrationsAsync(Guid tenantId, CancellationToken ct = default);
}

public record RegistrationRequest(
    string Username,
    string Password,
    string ContactUri,
    string RemoteIp,
    int RemotePort,
    int Expires,
    string? UserAgent,
    string? Transport,
    string? CallId,
    int CSeq,
    string? Via,
    Guid? TenantId
);

public record RegistrationResult(
    bool Success,
    string? Reason,
    int Expires,
    string? ContactUri
);

public record RegistrationInfo(
    string Username,
    string ContactUri,
    string RemoteIp,
    int RemotePort,
    string? UserAgent,
    DateTime ExpiresAt,
    bool IsActive
);
