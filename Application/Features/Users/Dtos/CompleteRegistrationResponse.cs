using Application.Dtos;

namespace Application.Features.Users.Dtos;

public class CompleteRegistrationResponse
{
    public bool Success { get; set; }
    public string? SecretKey { get; set; }
    public string? QrCodeUri { get; set; }
    public string? AccessToken { get; set; }
    public string? RefreshToken { get; set; }
    public UserDto? User { get; set; }
    public string Message { get; set; } = string.Empty;
}