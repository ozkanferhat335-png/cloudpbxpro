using CloudPBX.Domain.Enums;

namespace CloudPBX.Application.DTOs;

public record ExtensionDto(
    Guid Id,
    Guid TenantId,
    string Number,
    string DisplayName,
    string? FirstName,
    string? LastName,
    string? Email,
    string SipUsername,
    ExtensionStatus Status,
    ExtensionType Type,
    bool VoicemailEnabled,
    bool DoNotDisturb,
    bool CallForwardEnabled,
    string? CallForwardNumber,
    int CallForwardTimeout,
    string? OutboundCallerId,
    string? OutboundCallerName,
    int MaxConcurrentCalls,
    string? Department,
    string? Title,
    string? MobileNumber,
    bool RecordingEnabled,
    string? UserId,
    DateTime? LastSeen,
    DateTime CreatedAt
);

public record CreateExtensionRequest(
    string Number,
    string DisplayName,
    string SipUsername,
    string SipPassword,
    string? FirstName,
    string? LastName,
    string? Email,
    ExtensionType Type = ExtensionType.SipPhone,
    string? Department = null,
    string? Title = null,
    string? MobileNumber = null
);

public record UpdateExtensionRequest(
    string DisplayName,
    string? FirstName,
    string? LastName,
    string? Email,
    string? Department,
    string? Title,
    string? MobileNumber
);

public record SetCallForwardRequest(
    bool Enabled,
    string? Number,
    int Timeout = 30
);

public record SetVoicemailRequest(
    bool Enabled,
    string? Pin
);

public record ExtensionRegistrationDto(
    Guid Id,
    string Username,
    string ContactUri,
    string RemoteIp,
    int RemotePort,
    string? UserAgent,
    string? Transport,
    DateTime RegisteredAt,
    DateTime ExpiresAt,
    bool IsActive
);
