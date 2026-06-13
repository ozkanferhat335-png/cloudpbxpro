using CloudPBX.Domain.Enums;

namespace CloudPBX.Application.DTOs;

// IVR DTOs
public record IvrMenuDto(
    Guid Id,
    Guid TenantId,
    string Name,
    string? Description,
    string? WelcomeAudioPath,
    string? WelcomeText,
    bool UseTts,
    string? TtsVoice,
    int Timeout,
    int MaxRetries,
    string? TimeoutDestination,
    string? InvalidDestination,
    bool IsActive,
    string? DesignerJson,
    IEnumerable<IvrOptionDto> Options
);

public record IvrOptionDto(
    Guid Id,
    string Digit,
    string? Description,
    IvrDestinationType DestinationType,
    string? DestinationId,
    string? DestinationNumber,
    int SortOrder
);

public record CreateIvrMenuRequest(
    string Name,
    string? Description,
    string? WelcomeText,
    bool UseTts = false,
    string? TtsVoice = null,
    int Timeout = 5,
    int MaxRetries = 3
);

public record UpdateIvrMenuRequest(
    string Name,
    string? Description,
    int Timeout,
    int MaxRetries,
    string? TimeoutDestination,
    string? InvalidDestination
);

public record AddIvrOptionRequest(
    string Digit,
    string? Description,
    IvrDestinationType DestinationType,
    string? DestinationId,
    string? DestinationNumber
);

// Ring Group DTOs
public record RingGroupDto(
    Guid Id,
    Guid TenantId,
    string Name,
    string? Description,
    string Extension,
    RingGroupStrategy Strategy,
    int Timeout,
    string? NoAnswerDestination,
    bool IsActive,
    bool RecordingEnabled,
    IEnumerable<RingGroupMemberDto> Members
);

public record RingGroupMemberDto(
    Guid Id,
    Guid ExtensionId,
    string ExtensionNumber,
    string ExtensionDisplayName,
    int SortOrder,
    bool IsActive
);

public record CreateRingGroupRequest(
    string Name,
    string? Description,
    string Extension,
    RingGroupStrategy Strategy = RingGroupStrategy.RingAll,
    int Timeout = 30
);

public record UpdateRingGroupRequest(
    string Name,
    string? Description,
    RingGroupStrategy Strategy,
    int Timeout,
    string? NoAnswerDestination
);

public record AddRingGroupMemberRequest(
    Guid ExtensionId,
    int SortOrder = 1
);

// Queue DTOs
public record CallQueueDto(
    Guid Id,
    Guid TenantId,
    string Name,
    string? Description,
    string Extension,
    QueueStrategy Strategy,
    int MaxWaitTime,
    int MaxQueueSize,
    int AgentTimeout,
    bool IsActive,
    bool RecordingEnabled,
    int ServiceLevel,
    int ServiceLevelThreshold,
    IEnumerable<QueueAgentDto> Agents
);

public record QueueAgentDto(
    Guid Id,
    Guid ExtensionId,
    string ExtensionNumber,
    string ExtensionDisplayName,
    int Priority,
    AgentStatus Status,
    DateTime? LoginTime,
    int TotalCalls,
    int AnsweredCalls,
    int TalkTime,
    bool IsActive
);

public record CreateCallQueueRequest(
    string Name,
    string? Description,
    string Extension,
    QueueStrategy Strategy = QueueStrategy.RoundRobin,
    int MaxWaitTime = 300,
    int MaxQueueSize = 50,
    int AgentTimeout = 30
);

public record UpdateCallQueueRequest(
    string Name,
    string? Description,
    QueueStrategy Strategy,
    int MaxWaitTime,
    int MaxQueueSize,
    int AgentTimeout
);

public record AddQueueAgentRequest(
    Guid ExtensionId,
    int Priority = 1
);

public record QueueStatsDto(
    Guid QueueId,
    string QueueName,
    int WaitingCalls,
    int ActiveAgents,
    int AvailableAgents,
    double AverageWaitTime,
    double ServiceLevelPercent
);

// DID DTOs
public record DidDto(
    Guid Id,
    Guid TenantId,
    string Number,
    string? Description,
    DidDestinationType DestinationType,
    string? DestinationId,
    string? DestinationNumber,
    bool IsActive,
    string? Provider,
    string? Country,
    string? City,
    decimal MonthlyCost
);

public record CreateDidRequest(
    string Number,
    string? Description,
    string? Provider,
    string? Country,
    string? City,
    decimal MonthlyCost = 0
);

public record SetDidDestinationRequest(
    DidDestinationType DestinationType,
    string? DestinationId,
    string? DestinationNumber
);
