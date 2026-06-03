namespace Domain.Entities.Settings.app;

public class EmailNotificationSettings
{
    public bool enabled { get; set; } = true;
}

public class PushNotificationSettings
{
    public bool enabled { get; set; } = false;
}

public class WebhookSettings
{
    public string url { get; set; } = string.Empty;
}
