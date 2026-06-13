using CloudPBX.Domain.Enums;

namespace CloudPBX.PbxEngine.Models;

public class ParkedCall
{
    public string CallId { get; set; } = string.Empty;
    public Guid TenantId { get; set; }
    public string ParkSlot { get; set; } = string.Empty;
    public string CallerNumber { get; set; } = string.Empty;
    public string? CallerName { get; set; }
    public string ParkedBy { get; set; } = string.Empty;
    public DateTime ParkedAt { get; set; } = DateTime.UtcNow;
    public int TimeoutSeconds { get; set; } = 120;
    public CallParkStatus Status { get; set; } = CallParkStatus.Parked;
    public string? RetrievedBy { get; set; }
    public DateTime? RetrievedAt { get; set; }

    public bool IsExpired => DateTime.UtcNow > ParkedAt.AddSeconds(TimeoutSeconds);
    public int SecondsParked => (int)(DateTime.UtcNow - ParkedAt).TotalSeconds;
}
