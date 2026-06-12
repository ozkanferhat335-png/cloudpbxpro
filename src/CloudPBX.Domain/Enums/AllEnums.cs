namespace CloudPBX.Domain.Enums;

public enum TenantStatus { Active, Suspended, Trial, Expired }
public enum TenantPlan { Basic, Standard, Professional, Enterprise, Custom }
public enum ExtensionStatus { Active, Suspended, Disabled }
public enum ExtensionType { SipPhone, SoftPhone, WebRtc, Virtual, Fax }
public enum CallDirection { Inbound, Outbound, Internal }
public enum CallStatus { Initiated, Ringing, Answered, Ended, Failed, Busy, NoAnswer, Cancelled }
public enum DidDestinationType { Extension, IvrMenu, Queue, RingGroup, Voicemail, ExternalNumber, Announcement }
public enum IvrDestinationType { Extension, IvrMenu, Queue, RingGroup, Voicemail, ExternalNumber, Hangup, Operator }
public enum QueueStrategy { RingAll, RoundRobin, LeastCall, Random, LeastRecent, FewestCalls, Linear }
public enum RingGroupStrategy { RingAll, Hunt, MemoryHunt }
public enum AgentStatus { Available, Busy, Break, Offline, Ringing }
public enum UserRole { SuperAdmin, ResellerAdmin, TenantAdmin, Supervisor, Agent, Operator }
public enum UserStatus { Active, Suspended, Inactive }
public enum ResellerStatus { Active, Suspended, Inactive }
public enum BillingPlanType { Monthly, Annual, PayAsYouGo, Custom }
public enum SubscriptionStatus { Active, Suspended, Cancelled, Expired, Trial }
public enum InvoiceStatus { Draft, Sent, Paid, Overdue, Voided, Refunded }
public enum BlacklistType { Manual, Automatic, Fail2Ban, GeoBlock }
public enum RateLimitTarget { Ip, User, Tenant, SipUser, Api }
public enum SecuritySeverity { Low, Medium, High, Critical }
public enum WebhookEventType
{
    CallStarted, CallAnswered, CallEnded, CallFailed, CallTransferred,
    AgentLogin, AgentLogout, AgentStatusChanged,
    ExtensionCreated, ExtensionDeleted,
    TenantCreated, TenantSuspended,
    VoicemailReceived, RecordingReady,
    QueueJoined, QueueAbandoned, QueueAnswered
}
public enum CrmProvider { Salesforce, HubSpot, ZohoCrm, MicrosoftDynamics, Custom }
public enum RecordingFormat { Wav, Mp3, Ogg }
public enum SipTransport { UDP, TCP, TLS, WS, WSS }
public enum CodecType { G711u, G711a, G729, Opus, G722, G726 }
public enum AiTaskType { Transcription, Summarization, SentimentAnalysis, VoiceBot, AgentAssist }
public enum AiTaskStatus { Pending, Processing, Completed, Failed }
public enum CallParkStatus { Parked, Retrieved, TimedOut }
public enum TimeConditionType { BusinessHours, Holiday, Custom }
