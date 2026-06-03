namespace Application.Dtos;

public class SecuritySettingsDto
{
    public bool EnableBruteforceProtection { get; set; }
    public int MaxLoginAttempts { get; set; }
    public int LockoutMinutes { get; set; }
}
