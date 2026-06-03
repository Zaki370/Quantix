namespace Domain.Entities.Settings.security;

public class IpBlockingSettings
{
    public List<string> blockedIps { get; set; } = new();
}
