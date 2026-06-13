using CloudPBX.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace CloudPBX.API.Hubs;

/// <summary>
/// Real-time SignalR hub for live call events, agent status, and queue updates.
/// </summary>
[Authorize]
public class PbxHub : Hub
{
    private readonly IActiveCalls _activeCalls;
    private readonly ILogger<PbxHub> _logger;

    public PbxHub(IActiveCalls activeCalls, ILogger<PbxHub> logger)
    {
        _activeCalls = activeCalls;
        _logger = logger;
    }

    public override async Task OnConnectedAsync()
    {
        var tenantId = Context.User?.FindFirst("tenantId")?.Value;
        if (!string.IsNullOrEmpty(tenantId))
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"tenant:{tenantId}");
            _logger.LogInformation("Client {ConnectionId} joined tenant group {TenantId}", Context.ConnectionId, tenantId);
        }

        var userId = Context.User?.FindFirst("sub")?.Value;
        if (!string.IsNullOrEmpty(userId))
            await Groups.AddToGroupAsync(Context.ConnectionId, $"user:{userId}");

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        _logger.LogInformation("Client {ConnectionId} disconnected", Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }

    /// <summary>Subscribe to a specific queue's real-time updates</summary>
    public async Task SubscribeToQueue(string queueId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"queue:{queueId}");
        _logger.LogDebug("Client {ConnectionId} subscribed to queue {QueueId}", Context.ConnectionId, queueId);
    }

    /// <summary>Unsubscribe from queue updates</summary>
    public async Task UnsubscribeFromQueue(string queueId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"queue:{queueId}");
    }

    /// <summary>Agent sets their status</summary>
    public async Task SetAgentStatus(string status)
    {
        var userId = Context.User?.FindFirst("sub")?.Value;
        var tenantId = Context.User?.FindFirst("tenantId")?.Value;

        if (string.IsNullOrEmpty(tenantId)) return;

        await Clients.Group($"tenant:{tenantId}").SendAsync("AgentStatusChanged", new
        {
            UserId = userId,
            Status = status,
            Timestamp = DateTime.UtcNow
        });
    }

    /// <summary>Get active calls for current tenant</summary>
    public async Task GetActiveCalls()
    {
        var tenantIdStr = Context.User?.FindFirst("tenantId")?.Value;
        if (!Guid.TryParse(tenantIdStr, out var tenantId)) return;

        var calls = await _activeCalls.GetActiveCallsAsync(tenantId);
        await Clients.Caller.SendAsync("ActiveCalls", calls);
    }
}

/// <summary>
/// Helper service to push events to SignalR clients from other services.
/// </summary>
public class PbxHubNotifier
{
    private readonly IHubContext<PbxHub> _hubContext;

    public PbxHubNotifier(IHubContext<PbxHub> hubContext) => _hubContext = hubContext;

    public Task NotifyCallStarted(Guid tenantId, object callData)
        => _hubContext.Clients.Group($"tenant:{tenantId}").SendAsync("CallStarted", callData);

    public Task NotifyCallAnswered(Guid tenantId, object callData)
        => _hubContext.Clients.Group($"tenant:{tenantId}").SendAsync("CallAnswered", callData);

    public Task NotifyCallEnded(Guid tenantId, object callData)
        => _hubContext.Clients.Group($"tenant:{tenantId}").SendAsync("CallEnded", callData);

    public Task NotifyAgentStatusChanged(Guid tenantId, object agentData)
        => _hubContext.Clients.Group($"tenant:{tenantId}").SendAsync("AgentStatusChanged", agentData);

    public Task NotifyQueueUpdate(string queueId, object queueData)
        => _hubContext.Clients.Group($"queue:{queueId}").SendAsync("QueueUpdated", queueData);

    public Task NotifyUserEvent(string userId, string eventName, object data)
        => _hubContext.Clients.Group($"user:{userId}").SendAsync(eventName, data);
}
