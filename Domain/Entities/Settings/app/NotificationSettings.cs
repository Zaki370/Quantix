namespace Domain.Entities.Settings.app;

public class NotificationSettings
{
    public EmailNotificationSettings email { get; set; } = new();
    public PushNotificationSettings push { get; set; } = new();
    public WebhookSettings webhooks { get; set; } = new();
}
