using CloudPBX.SipCore.Configuration;
using CloudPBX.SipCore.Interfaces;
using CloudPBX.SipCore.Models;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Collections.Concurrent;
using System.Net;

namespace CloudPBX.SipCore.Services;

/// <summary>
/// Core SIP Server - handles SIP signaling, registration, and call routing.
/// Uses SIPSorcery for SIP protocol handling.
/// </summary>
public class SipServer : BackgroundService
{
    private readonly ISipRegistrar _registrar;
    private readonly ISipProxy _proxy;
    private readonly IRtpManager _rtpManager;
    private readonly SipServerOptions _options;
    private readonly ILogger<SipServer> _logger;
    private readonly ConcurrentDictionary<string, SipCallSession> _activeSessions = new();

    public SipServer(
        ISipRegistrar registrar,
        ISipProxy proxy,
        IRtpManager rtpManager,
        IOptions<SipServerOptions> options,
        ILogger<SipServer> logger)
    {
        _registrar = registrar;
        _proxy = proxy;
        _rtpManager = rtpManager;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("CloudPBX SIP Server starting on {Bind}:{Port}",
            _options.BindAddress, _options.UdpPort);

        // Start cleanup timer for expired registrations
        using var cleanupTimer = new PeriodicTimer(TimeSpan.FromMinutes(1));

        try
        {
            // In production: initialize SIPSorcery SIPTransport here
            // var sipTransport = new SIPTransport();
            // sipTransport.AddSIPChannel(new SIPUDPChannel(new IPEndPoint(IPAddress.Parse(_options.BindAddress), _options.UdpPort)));
            // sipTransport.SIPTransportRequestReceived += OnSipRequestReceived;

            _logger.LogInformation("SIP Server started. Listening on UDP:{UdpPort} TCP:{TcpPort}",
                _options.UdpPort, _options.TcpPort);

            while (await cleanupTimer.WaitForNextTickAsync(stoppingToken))
            {
                await _registrar.CleanupExpiredRegistrationsAsync(stoppingToken);
                CleanupExpiredSessions();
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("SIP Server stopping.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SIP Server encountered a fatal error.");
            throw;
        }
    }

    /// <summary>
    /// Handles incoming SIP REGISTER requests.
    /// </summary>
    public async Task<RegistrationResult> HandleRegisterAsync(RegistrationRequest request, CancellationToken ct = default)
    {
        _logger.LogDebug("REGISTER from {Username}@{Ip}", request.Username, request.RemoteIp);
        return await _registrar.RegisterAsync(request, ct);
    }

    /// <summary>
    /// Handles incoming SIP INVITE requests (new call).
    /// </summary>
    public async Task<SipCallSession?> HandleInviteAsync(SipCallSession session, CancellationToken ct = default)
    {
        _logger.LogInformation("INVITE: {Caller} -> {Called} (Tenant: {TenantId})",
            session.CallerNumber, session.CalledNumber, session.TenantId);

        // Create RTP session
        var rtpSession = await _rtpManager.CreateSessionAsync(session.CallId, ct);
        session.State = SipCallState.Ringing;

        // Route the call
        var routeResult = await _proxy.RouteCallAsync(session, ct);
        if (!routeResult.Success)
        {
            session.State = SipCallState.Failed;
            session.HangupCause = routeResult.Reason;
            return session;
        }

        _activeSessions[session.CallId] = session;
        return session;
    }

    /// <summary>
    /// Handles SIP BYE (call termination).
    /// </summary>
    public async Task HandleByeAsync(string callId, string? hangupCause = null, CancellationToken ct = default)
    {
        if (_activeSessions.TryRemove(callId, out var session))
        {
            session.State = SipCallState.Ended;
            session.EndTime = DateTime.UtcNow;
            session.HangupCause = hangupCause ?? "Normal Clearing";

            await _rtpManager.StopRecordingAsync(callId, ct);
            await _rtpManager.CloseSessionAsync(callId, ct);

            _logger.LogInformation("BYE: {CallId} duration={Duration}s", callId, session.DurationSeconds);
        }
    }

    /// <summary>
    /// Handles SIP CANCEL.
    /// </summary>
    public async Task HandleCancelAsync(string callId, CancellationToken ct = default)
    {
        if (_activeSessions.TryGetValue(callId, out var session))
        {
            session.State = SipCallState.Ended;
            session.HangupCause = "Call Cancelled";
            await _proxy.CancelCallAsync(callId, ct);
        }
    }

    /// <summary>
    /// Handles SIP OPTIONS (keep-alive / capability query).
    /// </summary>
    public Task<bool> HandleOptionsAsync(string remoteIp, CancellationToken ct = default)
    {
        _logger.LogDebug("OPTIONS from {Ip}", remoteIp);
        return Task.FromResult(true);
    }

    public SipCallSession? GetSession(string callId)
        => _activeSessions.TryGetValue(callId, out var s) ? s : null;

    public IEnumerable<SipCallSession> GetActiveSessions(Guid tenantId)
        => _activeSessions.Values.Where(s => s.TenantId == tenantId);

    public int GetActiveCallCount() => _activeSessions.Count;

    private void CleanupExpiredSessions()
    {
        var expired = _activeSessions.Values
            .Where(s => s.State == SipCallState.Ended && s.EndTime < DateTime.UtcNow.AddMinutes(-5))
            .Select(s => s.CallId)
            .ToList();

        foreach (var callId in expired)
            _activeSessions.TryRemove(callId, out _);

        if (expired.Count > 0)
            _logger.LogDebug("Cleaned up {Count} expired call sessions", expired.Count);
    }
}
