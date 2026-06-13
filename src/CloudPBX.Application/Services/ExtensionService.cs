using CloudPBX.Application.DTOs;
using CloudPBX.Application.Interfaces;
using CloudPBX.Domain.Entities;
using CloudPBX.Domain.Interfaces;

namespace CloudPBX.Application.Services;

public class ExtensionService : IExtensionService
{
    private readonly IUnitOfWork _uow;
    private readonly IPasswordHasher _passwordHasher;

    public ExtensionService(IUnitOfWork uow, IPasswordHasher passwordHasher)
    {
        _uow = uow;
        _passwordHasher = passwordHasher;
    }

    public async Task<ExtensionDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var ext = await _uow.Extensions.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Extension {id} not found.");
        return MapToDto(ext);
    }

    public async Task<ExtensionDto> GetByNumberAsync(Guid tenantId, string number, CancellationToken ct = default)
    {
        var ext = await _uow.Extensions.GetByNumberAsync(tenantId, number, ct)
            ?? throw new KeyNotFoundException($"Extension {number} not found.");
        return MapToDto(ext);
    }

    public async Task<IEnumerable<ExtensionDto>> GetByTenantAsync(Guid tenantId, CancellationToken ct = default)
    {
        var exts = await _uow.Extensions.GetByTenantAsync(tenantId, ct);
        return exts.Select(MapToDto);
    }

    public async Task<ExtensionDto> CreateAsync(Guid tenantId, CreateExtensionRequest request, CancellationToken ct = default)
    {
        var tenant = await _uow.Tenants.GetByIdAsync(tenantId, ct)
            ?? throw new KeyNotFoundException($"Tenant {tenantId} not found.");

        var currentCount = (await _uow.Extensions.GetByTenantAsync(tenantId, ct)).Count();
        if (currentCount >= tenant.MaxExtensions)
            throw new InvalidOperationException($"Tenant has reached the maximum extension limit ({tenant.MaxExtensions}).");

        if (await _uow.Extensions.NumberExistsAsync(tenantId, request.Number, ct))
            throw new InvalidOperationException($"Extension number '{request.Number}' already exists.");

        if (await _uow.Extensions.AnyAsync(e => e.SipUsername == request.SipUsername.ToLowerInvariant(), ct))
            throw new InvalidOperationException($"SIP username '{request.SipUsername}' already exists.");

        var hash = _passwordHasher.Hash(request.SipPassword);
        var ext = Extension.Create(tenantId, request.Number, request.DisplayName, request.SipUsername, hash);
        ext.Update(request.DisplayName, request.FirstName, request.LastName, request.Email,
            request.Department, request.Title, request.MobileNumber);

        await _uow.Extensions.AddAsync(ext, ct);
        await _uow.SaveChangesAsync(ct);
        return MapToDto(ext);
    }

    public async Task<ExtensionDto> UpdateAsync(Guid id, UpdateExtensionRequest request, CancellationToken ct = default)
    {
        var ext = await _uow.Extensions.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Extension {id} not found.");
        ext.Update(request.DisplayName, request.FirstName, request.LastName, request.Email,
            request.Department, request.Title, request.MobileNumber);
        _uow.Extensions.Update(ext);
        await _uow.SaveChangesAsync(ct);
        return MapToDto(ext);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var ext = await _uow.Extensions.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Extension {id} not found.");
        ext.SoftDelete();
        _uow.Extensions.Update(ext);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task SuspendAsync(Guid id, CancellationToken ct = default)
    {
        var ext = await _uow.Extensions.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Extension {id} not found.");
        ext.Suspend();
        _uow.Extensions.Update(ext);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task ActivateAsync(Guid id, CancellationToken ct = default)
    {
        var ext = await _uow.Extensions.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Extension {id} not found.");
        ext.Activate();
        _uow.Extensions.Update(ext);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task SetCallForwardAsync(Guid id, SetCallForwardRequest request, CancellationToken ct = default)
    {
        var ext = await _uow.Extensions.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Extension {id} not found.");
        ext.SetCallForward(request.Enabled, request.Number, request.Timeout);
        _uow.Extensions.Update(ext);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task SetDoNotDisturbAsync(Guid id, bool enabled, CancellationToken ct = default)
    {
        var ext = await _uow.Extensions.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Extension {id} not found.");
        ext.SetDoNotDisturb(enabled);
        _uow.Extensions.Update(ext);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task SetVoicemailAsync(Guid id, SetVoicemailRequest request, CancellationToken ct = default)
    {
        var ext = await _uow.Extensions.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Extension {id} not found.");
        ext.SetVoicemail(request.Enabled, request.Pin);
        _uow.Extensions.Update(ext);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task SetRecordingAsync(Guid id, bool enabled, CancellationToken ct = default)
    {
        var ext = await _uow.Extensions.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Extension {id} not found.");
        ext.SetRecording(enabled);
        _uow.Extensions.Update(ext);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task ChangePasswordAsync(Guid id, string newPassword, CancellationToken ct = default)
    {
        var ext = await _uow.Extensions.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Extension {id} not found.");
        var hash = _passwordHasher.Hash(newPassword);
        ext.UpdatePassword(hash);
        _uow.Extensions.Update(ext);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task<IEnumerable<ExtensionRegistrationDto>> GetRegistrationsAsync(Guid extensionId, CancellationToken ct = default)
    {
        var regs = await _uow.SipRegistrations.FindAsync(r => r.ExtensionId == extensionId && r.IsActive, ct);
        return regs.Select(r => new ExtensionRegistrationDto(
            r.Id, r.Username, r.ContactUri, r.RemoteIp, r.RemotePort,
            r.UserAgent, r.Transport, r.RegisteredAt, r.ExpiresAt, r.IsActive
        ));
    }

    private static ExtensionDto MapToDto(Extension e) => new(
        e.Id, e.TenantId, e.Number, e.DisplayName, e.FirstName, e.LastName,
        e.Email, e.SipUsername, e.Status, e.Type, e.VoicemailEnabled,
        e.DoNotDisturb, e.CallForwardEnabled, e.CallForwardNumber, e.CallForwardTimeout,
        e.OutboundCallerId, e.OutboundCallerName, e.MaxConcurrentCalls,
        e.Department, e.Title, e.MobileNumber, e.RecordingEnabled,
        e.UserId, e.LastSeen, e.CreatedAt
    );
}
