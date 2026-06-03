namespace Application.Dtos;

public class LicenseSettingsDto
{
    public int CacheHours { get; set; }
    public string PublicKeyPath { get; set; } = "";
    public string LicenseFolder { get; set; } = "";
}