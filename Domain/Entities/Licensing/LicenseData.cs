namespace Domain.Entities.Licensing;

public class LicenseData
{
    public string? LicenseId { get; set; }
    public string HardwareId { get; set; } = string.Empty;
    public string Expiry { get; set; } = string.Empty;
    public List<string>? AllowedHwIds { get; set; }
    public string GeneratedAt { get; set; } = string.Empty;
}