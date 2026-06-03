namespace Domain.Entities.Settings.system;

public class EmailSettings
{
    public SmtpSettings smtp { get; set; } = new();
}
