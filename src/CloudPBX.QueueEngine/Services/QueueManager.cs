using CloudPBX.Domain.Enums;
using CloudPBX.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace CloudPBX.QueueEngine.Services;

public class QueueManager
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<QueueManager> _logger;
    private readonly ConcurrentDictionary<Guid, Queue<QueuedCall>> _queues = new();

    public QueueManager(IUnitOfWork uow, ILogger<QueueManager> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public async Task<QueueResult> EnqueueCallAsync(Guid queueId, string callId, string callerNumber, CancellationToken ct = default)
    {
        var queue = await _uow.CallQueues.GetWithAgentsAsync(queueId, ct);
        if (queue is null)
            return new QueueResult(false, null, "Queue not found");

        if (!queue.IsActive)
            return new QueueResult(false, null, "Queue is inactive");

        var queuedCalls = _queues.GetOrAdd(queueId, _ => new Queue<QueuedCall>());

        if (queuedCalls.Count >= queue.MaxQueueSize)
        {
            _logger.LogWarning("Queue {QueueId} is full ({Size}/{Max})", queueId, queuedCalls.Count, queue.MaxQueueSize);
            return new QueueResult(false, null, "Queue is full");
        }

        var queuedCall = new QueuedCall(callId, callerNumber, queueId, DateTime.UtcNow);
        queuedCalls.Enqueue(queuedCall);

        _logger.LogInformation("Call {CallId} enqueued in {QueueName} (position {Pos})",
            callId, queue.Name, queuedCalls.Count);

        // Try to assign to available agent
        var agent = await FindAvailableAgentAsync(queue, ct);
        if (agent is not null)
        {
            return await AssignCallToAgentAsync(queueId, callId, agent, ct);
        }

        return new QueueResult(true, null, $"Position {queuedCalls.Count} in queue");
    }

    public async Task<QueueResult> AssignCallToAgentAsync(Guid queueId, string callId, Domain.Entities.QueueAgent agent, CancellationToken ct = default)
    {
        agent.SetBusy();
        _uow.CallQueues.Update(await _uow.CallQueues.GetByIdAsync(queueId, ct) ?? throw new InvalidOperationException());
        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("Call {CallId} assigned to agent {AgentId}", callId, agent.ExtensionId);
        return new QueueResult(true, agent.ExtensionId.ToString(), null);
    }

    public async Task AgentLoginAsync(Guid queueId, Guid extensionId, CancellationToken ct = default)
    {
        var queue = await _uow.CallQueues.GetWithAgentsAsync(queueId, ct);
        var agent = queue?.Agents.FirstOrDefault(a => a.ExtensionId == extensionId);
        if (agent is null) return;

        agent.Login();
        _uow.CallQueues.Update(queue!);
        await _uow.SaveChangesAsync(ct);
        _logger.LogInformation("Agent {ExtId} logged into queue {QueueId}", extensionId, queueId);
    }

    public async Task AgentLogoutAsync(Guid queueId, Guid extensionId, CancellationToken ct = default)
    {
        var queue = await _uow.CallQueues.GetWithAgentsAsync(queueId, ct);
        var agent = queue?.Agents.FirstOrDefault(a => a.ExtensionId == extensionId);
        if (agent is null) return;

        agent.Logout();
        _uow.CallQueues.Update(queue!);
        await _uow.SaveChangesAsync(ct);
        _logger.LogInformation("Agent {ExtId} logged out of queue {QueueId}", extensionId, queueId);
    }

    public async Task SetAgentStatusAsync(Guid queueId, Guid extensionId, AgentStatus status, CancellationToken ct = default)
    {
        var queue = await _uow.CallQueues.GetWithAgentsAsync(queueId, ct);
        var agent = queue?.Agents.FirstOrDefault(a => a.ExtensionId == extensionId);
        if (agent is null) return;

        switch (status)
        {
            case AgentStatus.Available: agent.SetAvailable(); break;
            case AgentStatus.Busy: agent.SetBusy(); break;
            case AgentStatus.Break: agent.SetBreak(); break;
            case AgentStatus.Offline: agent.Logout(); break;
        }

        _uow.CallQueues.Update(queue!);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task<QueueStatsDto> GetQueueStatsAsync(Guid queueId, CancellationToken ct = default)
    {
        var queue = await _uow.CallQueues.GetWithAgentsAsync(queueId, ct);
        if (queue is null) throw new KeyNotFoundException($"Queue {queueId} not found.");

        var waiting = _queues.TryGetValue(queueId, out var q) ? q.Count : 0;
        var activeAgents = queue.Agents.Count(a => a.Status != AgentStatus.Offline && a.IsActive);
        var availableAgents = queue.Agents.Count(a => a.Status == AgentStatus.Available && a.IsActive);

        return new QueueStatsDto(queueId, queue.Name, waiting, activeAgents, availableAgents, 0, 0);
    }

    private async Task<Domain.Entities.QueueAgent?> FindAvailableAgentAsync(Domain.Entities.CallQueue queue, CancellationToken ct)
    {
        var availableAgents = queue.Agents
            .Where(a => a.IsActive && a.Status == AgentStatus.Available)
            .ToList();

        if (!availableAgents.Any()) return null;

        return queue.Strategy switch
        {
            QueueStrategy.RingAll => availableAgents.First(),
            QueueStrategy.RoundRobin => availableAgents.OrderBy(a => a.LastCallTime ?? DateTime.MinValue).First(),
            QueueStrategy.LeastCall => availableAgents.OrderBy(a => a.TotalCalls).First(),
            QueueStrategy.Random => availableAgents[Random.Shared.Next(availableAgents.Count)],
            QueueStrategy.FewestCalls => availableAgents.OrderBy(a => a.AnsweredCalls).First(),
            _ => availableAgents.First()
        };
    }
}

public record QueuedCall(string CallId, string CallerNumber, Guid QueueId, DateTime EnqueuedAt);
public record QueueResult(bool Success, string? AgentId, string? Message);
public record QueueStatsDto(Guid QueueId, string QueueName, int WaitingCalls, int ActiveAgents, int AvailableAgents, double AverageWaitTime, double ServiceLevelPercent);
