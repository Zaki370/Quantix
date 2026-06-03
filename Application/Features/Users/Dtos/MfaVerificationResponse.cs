namespace Application.Features.Users.Dtos;

public class MfaVerificationResponse
{
    public bool IsValid { get; set; }
    public string? AccessToken { get; set; }
    public string? RefreshToken { get; set; }
    public UserDto? User { get; set; }
    public string Message { get; set; } = string.Empty;
}