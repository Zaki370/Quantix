namespace Application.Dtos;

public class MfaSettingsDto
{
    public bool Enabled { get; set; }
    public string IssuerName { get; set; } = "";
}
