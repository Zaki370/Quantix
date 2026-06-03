namespace Domain.Entities.Settings.app;

public class MaintenanceSettings
{
    public bool enabled { get; set; } = false;
    public string allowedIps { get; set; } = "127.0.0.1, ::1";
}
