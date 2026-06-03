namespace Application.Dtos;

public class EmailSettingsDto
{
    public string SmtpServer { get; set; } = "";
    public int SmtpPort { get; set; }
    public string Username { get; set; } = "";

    // Passwort wird NIE im Klartext zurückgegeben
    public string? Password { get; set; } = null;

    public string FromEmail { get; set; } = "";
    public string FromName { get; set; } = "";
}
