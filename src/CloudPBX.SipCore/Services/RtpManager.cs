using CloudPBX.SipCore.Configuration;
using CloudPBX.SipCore.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;

namespace CloudPBX.SipCore.Services;

public class RtpManager : IRtpManager
{
    private readonly SipServerOptions _options;
    private readonly ILogger<RtpManager> _logger;
    private readonly ConcurrentDictionary<string, RtpSession> _sessions = new();
    private readonly ConcurrentDictionary<string, CancellationTokenSource> _recordingTokens = new();
    private readonly object _portLock = new();
    private readonly HashSet<int> _usedPorts = new();
    private int _nextPort;

    public RtpManager(IOptions<SipServerOptions> options, ILogger<RtpManager> logger)
    {
        _options = options.Value;
        _logger = logger;
        _nextPort = _options.RtpPortStart;
    }

    public Task<RtpSession> CreateSessionAsync(string callId, CancellationToken ct = default)
    {
        var port = AllocatePort();
        var localIp = _options.PublicIp ?? GetLocalIp();

        var session = new RtpSession(callId, localIp, port, null, null, "PCMU", false, DateTime.UtcNow);
        _sessions[callId] = session;

        _logger.LogDebug("RTP session created for call {CallId} on {Ip}:{Port}", callId, localIp, port);
        return Task.FromResult(session);
    }

    public Task<bool> StartRecordingAsync(string callId, string outputPath, CancellationToken ct = default)
    {
        if (!_sessions.ContainsKey(callId))
        {
            _logger.LogWarning("Cannot start recording: no RTP session for call {CallId}", callId);
            return Task.FromResult(false);
        }

        var cts = new CancellationTokenSource();
        _recordingTokens[callId] = cts;

        // In production, this would use SIPSorcery's RTP recording capabilities
        // For now, we track the recording state
        var session = _sessions[callId];
        _sessions[callId] = session with { IsRecording = true };

        _logger.LogInformation("Recording started for call {CallId} -> {Path}", callId, outputPath);
        return Task.FromResult(true);
    }

    public Task<bool> StopRecordingAsync(string callId, CancellationToken ct = default)
    {
        if (_recordingTokens.TryRemove(callId, out var cts))
        {
            cts.Cancel();
            cts.Dispose();
        }

        if (_sessions.TryGetValue(callId, out var session))
            _sessions[callId] = session with { IsRecording = false };

        _logger.LogInformation("Recording stopped for call {CallId}", callId);
        return Task.FromResult(true);
    }

    public Task CloseSessionAsync(string callId, CancellationToken ct = default)
    {
        if (_sessions.TryRemove(callId, out var session))
        {
            ReleasePort(session.LocalPort);
            _logger.LogDebug("RTP session closed for call {CallId}", callId);
        }

        if (_recordingTokens.TryRemove(callId, out var cts))
        {
            cts.Cancel();
            cts.Dispose();
        }

        return Task.CompletedTask;
    }

    public Task<RtpStats?> GetStatsAsync(string callId, CancellationToken ct = default)
    {
        if (!_sessions.ContainsKey(callId))
            return Task.FromResult<RtpStats?>(null);

        // In production, retrieve actual stats from SIPSorcery RTP session
        var stats = new RtpStats(callId, 0, 0, 0, 0.0, 0.0, "PCMU");
        return Task.FromResult<RtpStats?>(stats);
    }

    public int AllocatePort()
    {
        lock (_portLock)
        {
            for (int i = _options.RtpPortStart; i < _options.RtpPortEnd; i += 2)
            {
                if (!_usedPorts.Contains(i) && IsPortAvailable(i))
                {
                    _usedPorts.Add(i);
                    return i;
                }
            }
            throw new InvalidOperationException("No RTP ports available.");
        }
    }

    public void ReleasePort(int port)
    {
        lock (_portLock)
            _usedPorts.Remove(port);
    }

    private static bool IsPortAvailable(int port)
    {
        try
        {
            using var udp = new UdpClient(port);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static string GetLocalIp()
    {
        try
        {
            using var socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, 0);
            socket.Connect("8.8.8.8", 65530);
            return (socket.LocalEndPoint as IPEndPoint)?.Address.ToString() ?? "127.0.0.1";
        }
        catch
        {
            return "127.0.0.1";
        }
    }
}
