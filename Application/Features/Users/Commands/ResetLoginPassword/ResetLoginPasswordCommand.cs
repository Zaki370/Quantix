using MediatR;

namespace Application.Features.Users.Commands.ResetLoginPassword;

public class ResetLoginPasswordCommand : IRequest
{
    public string Token { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}