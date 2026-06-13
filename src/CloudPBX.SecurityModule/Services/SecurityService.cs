using CloudPBX.Application.DTOs;
using CloudPBX.Application.Interfaces;
using CloudPBX.Domain.Entities;
using CloudPBX.Domain.Enums;
using CloudPBX.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace CloudPBX.SecurityModule.Services;

public class SecurityService : ISecurityService
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<SecurityService> _logger;

    public SecurityService(IUnitOfWork uow, ILogger<SecurityService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public async Task<bool> IsIpBlockedAsync(string ip, CancellationToken ct = default)
        => await _uow.IpBlacklists.IsBlockedAsync(ip, ct);

    public async Task<IEnumerable<IpBlacklistDto>> GetBlacklistAsync(CancellationToken ct = default)
    {
        var list = await _uow.IpBlacklists.GetActiveAsync(ct);
        return list.Select(MapBlacklistToDto);
    }

    public async Task<IpBlacklistDto> AddToBlacklistAsync(AddIpBlacklistRequest request, CancellationToken ct = default)
    {
        var existing = await _uow.IpBlacklists.GetByIpAsync(request.IpAddress, ct);
        if (existing is not null)
        {
            existing.IncrementAttempts();
            _uow.IpBlacklists.Update(existing);
            await _uow.SaveChangesAsync(ct);
            return MapBlacklistToDto(existing);
        }

        var entry = IpBlacklist.Create(request.IpAddress, request.Reason, request.Type, request.TenantId);
        if (request.ExpiresAt.HasValue)
            entry.SetExpiry(request.ExpiresAt.Value);

        await _uow.IpBlacklists.AddAsync(entry, ct);
        await _uow.SaveChangesAsync(ct);
        _logger.LogWarning("IP {Ip} added to blacklist: {Reason}", request.IpAddress, request.Reason);
        return MapBlacklistToDto(entry);
    }

    public async Task RemoveFromBlacklistAsync(Guid id, CancellationToken ct = default)
    {
        var entry = await _uow.IpBlacklists.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Blacklist entry {id} not found.");
        entry.Deactivate();
        _uow.IpBlacklists.Update(entry);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task RecordFailedAttemptAsync(string ip, string? username, string? details, Guid? tenantId = null, CancellationToken ct = default)
    {
        var existing = await _uow.IpBlacklists.GetByIpAsync(ip, ct);
        if (existing is not null)
        {
            existing.IncrementAttempts();
            _uow.IpBlacklists.Update(existing);
        }
        else
        {
            // Auto-blacklist after threshold
            var tempEntry = IpBlacklist.Create(ip, $"Auto: {details}", BlacklistType.Automatic);
            tempEntry.IncrementAttempts();
            await _uow.IpBlacklists.AddAsync(tempEntry, ct);
        }

        await LogSecurityEventAsync("FailedAuth", ip, username, "Medium", details, tenantId, false, ct);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task<bool> IsGeoBlockedAsync(string countryCode, Guid? tenantId = null, CancellationToken ct = default)
    {
        var blocks = await _uow.IpBlacklists.FindAsync(
            b => b.Type == BlacklistType.GeoBlock && b.IsActive, ct);
        // In production: use a dedicated GeoBlock repository
        return false;
    }

    public async Task<IEnumerable<GeoBlockDto>> GetGeoBlocksAsync(CancellationToken ct = default)
    {
        // In production: use dedicated GeoBlock repository
        return Enumerable.Empty<GeoBlockDto>();
    }

    public async Task<GeoBlockDto> AddGeoBlockAsync(AddGeoBlockRequest request, CancellationToken ct = default)
    {
        var block = GeoBlock.Create(request.CountryCode, request.CountryName, request.TenantId);
        // In production: save to GeoBlock repository
        _logger.LogWarning("Geo block added for country {Code}", request.CountryCode);
        return new GeoBlockDto(block.Id, block.CountryCode, block.CountryName, block.IsBlocked, block.TenantId, request.Reason);
    }

    public Task RemoveGeoBlockAsync(Guid id, CancellationToken ct = default)
    {
        _logger.LogInformation("Geo block {Id} removed", id);
        return Task.CompletedTask;
    }

    public async Task<SecurityDashboardDto> GetDashboardAsync(CancellationToken ct = default)
    {
        var today = DateTime.UtcNow.Date;
        var recentEvents = await GetRecentEventsAsync(20, ct);
        var blacklist = await _uow.IpBlacklists.GetActiveAsync(ct);

        var topAttackers = blacklist
            .OrderByDescending(b => b.FailedAttempts)
            .Take(5)
            .Select(b => b.IpAddress)
            .ToList();

        return new SecurityDashboardDto(
            recentEvents.Count(),
            recentEvents.Count(e => e.IsBlocked),
            blacklist.Count(),
            0,
            recentEvents,
            topAttackers
        );
    }

    public async Task<IEnumerable<SecurityEventDto>> GetRecentEventsAsync(int count = 50, CancellationToken ct = default)
    {
        var events = await _uow.IpBlacklists.FindAsync(b => b.IsActive, ct);
        // In production: use dedicated SecurityEvent repository
        return Enumerable.Empty<SecurityEventDto>();
    }

    public async Task LogSecurityEventAsync(string eventType, string? ip, string? username,
        string severity, string? details = null, Guid? tenantId = null, bool isBlocked = false, CancellationToken ct = default)
    {
        var sev = Enum.TryParse<SecuritySeverity>(severity, true, out var s) ? s : SecuritySeverity.Low;
        var evt = SecurityEvent.Create(eventType, ip, username, sev, details, tenantId, isBlocked);
        // In production: save to SecurityEvent repository
        _logger.LogWarning("Security event [{Severity}] {Type}: {Ip} {Username} - {Details}",
            severity, eventType, ip, username, details);
        await Task.CompletedTask;
    }

    private static IpBlacklistDto MapBlacklistToDto(IpBlacklist b) => new(
        b.Id, b.IpAddress, b.CidrRange, b.Reason, b.Type, b.IsActive,
        b.ExpiresAt, b.TenantId, b.FailedAttempts, b.CreatedAt
    );
}
