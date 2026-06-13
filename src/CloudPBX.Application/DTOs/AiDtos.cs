using CloudPBX.Domain.Enums;

namespace CloudPBX.Application.DTOs;

public record AiTaskDto(
    Guid Id,
    Guid TenantId,
    string CallId,
    AiTaskType TaskType,
    AiTaskStatus Status,
    string? Result,
    string? ErrorMessage,
    DateTime CreatedAt,
    DateTime? CompletedAt
);

public record TranscriptionRequest(
    string CallId,
    string AudioPath,
    string? Language = "tr"
);

public record TranscriptionResult(
    string CallId,
    string Transcript,
    double Confidence,
    string Language,
    IEnumerable<TranscriptSegment> Segments
);

public record TranscriptSegment(
    double StartTime,
    double EndTime,
    string Text,
    string Speaker
);

public record SummarizationRequest(
    string CallId,
    string Transcript
);

public record SummarizationResult(
    string CallId,
    string Summary,
    IEnumerable<string> KeyPoints,
    string? ActionItems
);

public record SentimentAnalysisRequest(
    string CallId,
    string Transcript
);

public record SentimentAnalysisResult(
    string CallId,
    string OverallSentiment,
    double PositiveScore,
    double NegativeScore,
    double NeutralScore,
    string? CustomerSentiment,
    string? AgentSentiment
);

public record VoiceBotRequest(
    string CallId,
    Guid TenantId,
    string CallerNumber,
    string? Language = "tr"
);

public record VoiceBotResponse(
    string CallId,
    string ResponseText,
    string? AudioPath,
    bool ShouldTransfer,
    string? TransferTarget,
    bool ShouldHangup
);

public record AiDashboardDto(
    int TotalTranscriptions,
    int TotalSummarizations,
    int TotalSentimentAnalyses,
    double AveragePositiveSentiment,
    double AverageNegativeSentiment,
    IEnumerable<AiTaskDto> RecentTasks
);
