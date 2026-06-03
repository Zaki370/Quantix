namespace Domain.Entities.Settings.app;

public class AppSettings
{
    public UiSettings ui { get; set; } = new();
    public NotificationSettings notifications { get; set; } = new();
    public MaintenanceSettings maintenance { get; set; } = new();
}
