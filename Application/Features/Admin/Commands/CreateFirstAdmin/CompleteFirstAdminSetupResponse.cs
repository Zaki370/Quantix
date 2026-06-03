using Application.Dtos;

namespace Application.Features.Admin.Commands.CreateFirstAdmin;

public class CompleteFirstAdminSetupResponse
{
    public bool Success { get; set; }
    public string? AccessToken { get; set; }
    public string? RefreshToken { get; set; }
    public UserDto? User { get; set; }
    public string? Message { get; set; }
}