using CloudPBX.Domain.Enums;

namespace CloudPBX.Application.DTOs;

public record CrmIntegrationDto(
    Guid Id,
    Guid TenantId,
    CrmProvider Provider,
    string? InstanceUrl,
    bool IsActive,
    DateTime? LastSyncAt,
    DateTime CreatedAt
);

public record CreateCrmIntegrationRequest(
    CrmProvider Provider,
    string? InstanceUrl,
    string ApiKey,
    string? ClientId,
    string? ClientSecret,
    string? AccessToken,
    string? RefreshToken
);

public record CrmContactDto(
    string Id,
    string? FirstName,
    string? LastName,
    string FullName,
    string? Email,
    string? Phone,
    string? Company,
    string? Title,
    CrmProvider Provider,
    string? ProfileUrl
);

public record CrmCallLogRequest(
    string ContactId,
    string CallId,
    string CallerNumber,
    string CalledNumber,
    DateTime StartTime,
    int Duration,
    string? Notes,
    string? RecordingUrl
);

public record CrmLookupRequest(
    Guid TenantId,
    string PhoneNumber
);

public record CrmLookupResult(
    bool Found,
    CrmContactDto? Contact,
    CrmProvider? Provider
);
