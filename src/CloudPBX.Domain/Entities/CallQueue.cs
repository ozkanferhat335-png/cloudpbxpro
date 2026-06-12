using CloudPBX.Domain.Enums;

namespace CloudPBX.Domain.Entities;

public class CallQueue : TenantEntity
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string Extension { get; private set; } = string.Empty;
    public QueueStrategy Strategy { get; private set; } = QueueStrategy.RoundRobin;
    public int MaxWaitTime { get; private set; } = 300;
    public int MaxQueueSize { get; private set; } = 50;
    public int AgentTimeout { get; private set; } = 30;
    public int RetryDelay { get; private set; } = 5;
    public string? MohClass { get; private set; }
    public string? WelcomeAudioPath { get; private set; }
    public string? PeriodicAudioPath { get; private set; }
    public int PeriodicAudioInterval { get; private set; } = 60;
    public bool AnnouncePosition { get; private set; } = true;
    public bool AnnounceHoldTime { get; private set; } = true;
    public string? TimeoutDestination { get; private set; }
    public string? FullDestination { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool RecordingEnabled { get; private set; } = false;
    public int ServiceLevel { get; private set; } = 20;
    public int ServiceLevelThreshold { get; private set; } = 60;

    public ICollection<QueueAgent> Agents { get; private set; } = new List<QueueAgent>();

    private CallQueue() { }

    public static CallQueue Create(Guid tenantId, string name, string extension, QueueStrategy strategy = QueueStrategy.RoundRobin)
    {
        var queue = new CallQueue
        {
            Id = Guid.NewGuid(),
            Name = name,
            Extension = extension,
            Strategy = strategy,
            CreatedAt = DateTime.UtcNow
        };
        queue.SetTenant(tenantId);
        return queue;
    }

    public void Update(string name, string? description, QueueStrategy strategy,
        int maxWaitTime, int maxQueueSize, int agentTimeout)
    {
        Name = name;
        Description = description;
        Strategy = strategy;
        MaxWaitTime = maxWaitTime;
        MaxQueueSize = maxQueueSize;
        AgentTimeout = agentTimeout;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
}

public class QueueAgent : TenantEntity
{
    public Guid QueueId { get; private set; }
    public Guid ExtensionId { get; private set; }
    public int Priority { get; private set; } = 1;
    public AgentStatus Status { get; private set; } = AgentStatus.Offline;
    public DateTime? LoginTime { get; private set; }
    public DateTime? LastCallTime { get; private set; }
    public int TotalCalls { get; private set; } = 0;
    public int AnsweredCalls { get; private set; } = 0;
    public int TalkTime { get; private set; } = 0;
    public bool IsActive { get; private set; } = true;

    public CallQueue? Queue { get; private set; }
    public Extension? Extension { get; private set; }

    private QueueAgent() { }

    public static QueueAgent Create(Guid tenantId, Guid queueId, Guid extensionId, int priority = 1)
    {
        var agent = new QueueAgent
        {
            Id = Guid.NewGuid(),
            QueueId = queueId,
            ExtensionId = extensionId,
            Priority = priority,
            CreatedAt = DateTime.UtcNow
        };
        agent.SetTenant(tenantId);
        return agent;
    }

    public void Login() { Status = AgentStatus.Available; LoginTime = DateTime.UtcNow; }
    public void Logout() { Status = AgentStatus.Offline; LoginTime = null; }
    public void SetBusy() => Status = AgentStatus.Busy;
    public void SetAvailable() => Status = AgentStatus.Available;
    public void SetBreak() => Status = AgentStatus.Break;
    public void RecordCall(int duration) { TotalCalls++; AnsweredCalls++; TalkTime += duration; LastCallTime = DateTime.UtcNow; }
}
