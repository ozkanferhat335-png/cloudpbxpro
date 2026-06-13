namespace CloudPBX.SipCore.Configuration;

public class SipServerOptions
{
    public const string SectionName = "SipServer";

    public string BindAddress { get; set; } = "0.0.0.0";
    public int UdpPort { get; set; } = 5060;
    public int TcpPort { get; set; } = 5060;
    public int TlsPort { get; set; } = 5061;
    public int WsPort { get; set; } = 5062;
    public int WssPort { get; set; } = 5063;
    public string? TlsCertPath { get; set; }
    public string? TlsCertPassword { get; set; }
    public string Domain { get; set; } = "localhost";
    public string? PublicIp { get; set; }
    public string? StunServer { get; set; } = "stun.l.google.com:19302";
    public string? TurnServer { get; set; }
    public string? TurnUsername { get; set; }
    public string? TurnPassword { get; set; }
    public int DefaultRegistrationExpiry { get; set; } = 3600;
    public int MinRegistrationExpiry { get; set; } = 60;
    public int MaxRegistrationExpiry { get; set; } = 7200;
    public int MaxConcurrentCalls { get; set; } = 2000;
    public bool EnableRecording { get; set; } = true;
    public string RecordingPath { get; set; } = "/var/recordings";
    public string RecordingFormat { get; set; } = "wav";
    public int RtpPortStart { get; set; } = 10000;
    public int RtpPortEnd { get; set; } = 20000;
    public bool EnableSrtp { get; set; } = false;
    public int MaxFailedAuthAttempts { get; set; } = 5;
    public int FailedAuthBanMinutes { get; set; } = 30;
    public List<string> AllowedCodecs { get; set; } = new() { "PCMU", "PCMA", "G729", "opus" };
}
