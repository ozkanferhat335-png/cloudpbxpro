namespace CloudPBX.SipCore.Interfaces;

public interface IRtpManager
{
    Task<RtpSession> CreateSessionAsync(string callId, CancellationToken ct = default);
    Task<bool> StartRecordingAsync(string callId, string outputPath, CancellationToken ct = default);
    Task<bool> StopRecordingAsync(string callId, CancellationToken ct = default);
    Task CloseSessionAsync(string callId, CancellationToken ct = default);
    Task<RtpStats?> GetStatsAsync(string callId, CancellationToken ct = default);
    int AllocatePort();
    void ReleasePort(int port);
}

public record RtpSession(
    string CallId,
    string LocalIp,
    int LocalPort,
    string? RemoteIp,
    int? RemotePort,
    string Codec,
    bool IsRecording,
    DateTime CreatedAt
);

public record RtpStats(
    string CallId,
    long PacketsSent,
    long PacketsReceived,
    long PacketsLost,
    double Jitter,
    double Latency,
    string Codec
);
