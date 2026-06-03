namespace Application.Features.Users.Dtos;

public class LoginResponseDto
{
    public string? AccessToken { get; set; }
    public string? RefreshToken { get; set; }
    public int ExpiresIn { get; set; }
    public UserDto? User { get; set; }

    // MFA
    public bool RequiresMfa { get; set; }
    public string? MfaToken { get; set; }
    public string? MfaMethod { get; set; }
    public bool AdminSetupRequired { get; set; }
    public bool RequiresMfaSetup { get; set; }

    // Setup für Default-Admin
    public bool RequiresSetup { get; set; }
    public string? SetupToken { get; set; }
    public string? Email { get; set; }
    public string? Message { get; set; }
}