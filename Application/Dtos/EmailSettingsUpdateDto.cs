namespace Application.Dtos;

public class EmailSettingsUpdateDto
{
    public string SmtpServer { get; set; } = "";
    public int SmtpPort { get; set; }
    public string Username { get; set; } = "";

    // Wenn leer → Passwort NICHT ändern
    // Wenn gesetzt → Passwort aktualisieren
    public string? Password { get; set; }

    public string FromEmail { get; set; } = "";
    public string FromName { get; set; } = "";
}
