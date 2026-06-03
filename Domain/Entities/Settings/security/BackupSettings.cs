namespace Domain.Entities.Settings.security;

public class BackupSettings
{
    public string frequency { get; set; } = "daily";
    public int retentionDays { get; set; } = 30;
}
