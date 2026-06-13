using CloudPBX.Application.DTOs;

namespace CloudPBX.Application.Interfaces;

public interface ISecurityService
{
    Task<bool> IsIpBlockedAsync(string ip, CancellationToken ct = default);
    Task<IEnumerable<IpBlacklistDto>> GetBlacklistAsync(CancellationToken ct = default);
    Task<IpBlacklistDto> AddToBlacklistAsync(AddIpBlacklistRequest request, CancellationToken ct = default);
    Task RemoveFromBlacklistAsync(Guid id, CancellationToken ct = default);
    Task RecordFailedAttemptAsync(string ip, string? username, string? details, Guid? tenantId = null, CancellationToken ct = default);
    Task<bool> IsGeoBlockedAsync(string countryCode, Guid? tenantId = null, CancellationToken ct = default);
    Task<IEnumerable<GeoBlockDto>> GetGeoBlocksAsync(CancellationToken ct = default);
    Task<GeoBlockDto> AddGeoBlockAsync(AddGeoBlockRequest request, CancellationToken ct = default);
    Task RemoveGeoBlockAsync(Guid id, CancellationToken ct = default);
    Task<SecurityDashboardDto> GetDashboardAsync(CancellationToken ct = default);
    Task<IEnumerable<SecurityEventDto>> GetRecentEventsAsync(int count = 50, CancellationToken ct = default);
    Task LogSecurityEventAsync(string eventType, string? ip, string? username, string severity, string? details = null, Guid? tenantId = null, bool isBlocked = false, CancellationToken ct = default);
}
