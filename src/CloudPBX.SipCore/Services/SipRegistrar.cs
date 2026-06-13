using CloudPBX.Application.Interfaces;
using CloudPBX.Domain.Entities;
using CloudPBX.Domain.Interfaces;
using CloudPBX.SipCore.Configuration;
using CloudPBX.SipCore.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CloudPBX.SipCore.Services;

public class SipRegistrar : ISipRegistrar
{
    private readonly IUnitOfWork _uow;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ISecurityService _security;
    private readonly SipServerOptions _options;
    private readonly ILogger<SipRegistrar> _logger;

    public SipRegistrar(
        IUnitOfWork uow,
        IPasswordHasher passwordHasher,
        ISecurityService security,
        IOptions<SipServerOptions> options,
        ILogger<SipRegistrar> logger)
    {
        _uow = uow;
        _passwordHasher = passwordHasher;
        _security = security;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<RegistrationResult> RegisterAsync(RegistrationRequest request, CancellationToken ct = default)
    {
        // Security check: IP blacklist
        if (await _security.IsIpBlockedAsync(request.RemoteIp, ct))
        {
            _logger.LogWarning("REGISTER blocked from blacklisted IP {Ip}", request.RemoteIp);
            return new RegistrationResult(false, "IP blocked", 0, null);
        }

        // Find extension by SIP username
        var extension = await _uow.Extensions.GetBySipUsernameAsync(request.Username, ct);
        if (extension is null)
        {
            await _security.RecordFailedAttemptAsync(request.RemoteIp, request.Username,
                "Unknown SIP user", null, ct);
            _logger.LogWarning("REGISTER failed: unknown user {Username} from {Ip}", request.Username, request.RemoteIp);
            return new RegistrationResult(false, "Unauthorized", 0, null);
        }

        // Verify password (SIP MD5 digest or plain)
        if (!_passwordHasher.Verify(request.Password, extension.SipPasswordHash))
        {
            await _security.RecordFailedAttemptAsync(request.RemoteIp, request.Username,
                "Invalid SIP password", extension.TenantId, ct);
            _logger.LogWarning("REGISTER auth failed for {Username} from {Ip}", request.Username, request.RemoteIp);
            return new RegistrationResult(false, "Unauthorized", 0, null);
        }

        // Check tenant status
        var tenant = await _uow.Tenants.GetByIdAsync(extension.TenantId, ct);
        if (tenant is null || tenant.Status == Domain.Enums.TenantStatus.Suspended)
        {
            return new RegistrationResult(false, "Tenant suspended", 0, null);
        }

        // Clamp expiry
        var expires = Math.Clamp(request.Expires, _options.MinRegistrationExpiry, _options.MaxRegistrationExpiry);

        // Handle de-registration (Expires: 0)
        if (request.Expires == 0)
        {
            await DeregisterAsync(request.Username, request.CallId ?? string.Empty, ct);
            return new RegistrationResult(true, null, 0, null);
        }

        // Upsert registration
        var existing = await _uow.SipRegistrations.GetActiveByUsernameAsync(request.Username, ct);
        if (existing is not null)
        {
            existing.Refresh(request.ContactUri, request.RemoteIp, request.RemotePort, expires);
            _uow.SipRegistrations.Update(existing);
        }
        else
        {
            var reg = SipRegistration.Create(
                extension.TenantId, extension.Id, request.Username,
                request.ContactUri, request.RemoteIp, request.RemotePort,
                expires, request.UserAgent, request.Transport,
                request.CallId, request.CSeq);
            await _uow.SipRegistrations.AddAsync(reg, ct);
        }

        extension.UpdateLastSeen();
        _uow.Extensions.Update(extension);
        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("REGISTER success: {Username} from {Ip}:{Port} expires={Expires}",
            request.Username, request.RemoteIp, request.RemotePort, expires);

        return new RegistrationResult(true, null, expires, request.ContactUri);
    }

    public async Task<bool> DeregisterAsync(string username, string callId, CancellationToken ct = default)
    {
        var reg = await _uow.SipRegistrations.GetActiveByUsernameAsync(username, ct);
        if (reg is null) return false;

        reg.Deregister();
        _uow.SipRegistrations.Update(reg);
        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("DEREGISTER: {Username}", username);
        return true;
    }

    public async Task<RegistrationInfo?> GetRegistrationAsync(string username, CancellationToken ct = default)
    {
        var reg = await _uow.SipRegistrations.GetActiveByUsernameAsync(username, ct);
        if (reg is null) return null;

        return new RegistrationInfo(
            reg.Username, reg.ContactUri, reg.RemoteIp, reg.RemotePort,
            reg.UserAgent, reg.ExpiresAt, reg.IsActive);
    }

    public async Task CleanupExpiredRegistrationsAsync(CancellationToken ct = default)
    {
        var expired = await _uow.SipRegistrations.GetExpiredAsync(ct);
        foreach (var reg in expired)
        {
            reg.Deregister();
            _uow.SipRegistrations.Update(reg);
        }
        if (expired.Any())
        {
            await _uow.SaveChangesAsync(ct);
            _logger.LogInformation("Cleaned up {Count} expired SIP registrations", expired.Count());
        }
    }

    public async Task<IEnumerable<RegistrationInfo>> GetAllRegistrationsAsync(Guid tenantId, CancellationToken ct = default)
    {
        var regs = await _uow.SipRegistrations.GetActiveByTenantAsync(tenantId, ct);
        return regs.Select(r => new RegistrationInfo(
            r.Username, r.ContactUri, r.RemoteIp, r.RemotePort,
            r.UserAgent, r.ExpiresAt, r.IsActive));
    }
}
