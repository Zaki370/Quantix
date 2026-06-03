namespace Application.Common.Models;

public class AppReadyState
{
    public bool IsAdminSetupRequired { get; set; }
    public bool IsLicenseValid { get; set; }
    public bool IsAppReady { get; set; }
}
