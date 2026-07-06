namespace Domain.Entities.Licensing;

public class LicenseRequest
{
    public string HardwareId { get; set; } = string.Empty;
    public string GeneratedAt { get; set; } = string.Empty;
    public string MachineName { get; set; } = string.Empty;
}