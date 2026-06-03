namespace Domain.Entities.Settings.system;

public class SmtpSettings
{
    public string host { get; set; } = string.Empty;
    public int port { get; set; } = 587;
    public string username { get; set; } = string.Empty;
    public string password { get; set; } = string.Empty;
    public string fromName { get; set; } = string.Empty;
    public string fromEmail { get; set; } = string.Empty;
}
