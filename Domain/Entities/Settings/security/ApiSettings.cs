namespace Domain.Entities.Settings.security;

public class ApiSettings
{
    public int tokenRotationDays { get; set; } = 30;
    public string allowedScopes { get; set; } = "read write";
}
