namespace Domain.Entities.Settings.security;

public class SecuritySettings
{
    public ApiSettings api { get; set; } = new();
    public RateLimitSettings rateLimit { get; set; } = new();
    public IpBlockingSettings ipBlocking { get; set; } = new();
    public BackupSettings backup { get; set; } = new();
}
