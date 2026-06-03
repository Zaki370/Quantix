namespace Application.Common.Settings;

public class LicenseSettings
{
    public int CacheHours { get; set; } = 1;
    public string PublicKeyPath { get; set; } = string.Empty;
    public string LicenseFolder { get; set; } = string.Empty;
    public string RequestFileName { get; set; } = "license-request.lic";
    public string ResponseFileName { get; set; } = "license-response.lic";
}