using MediatR;

namespace Application.Features.Users.Commands.Logout;

public class LogoutCommand : IRequest
{
    public string RefreshToken { get; set; } = string.Empty;
    public string? IpAddress { get; set; }
}