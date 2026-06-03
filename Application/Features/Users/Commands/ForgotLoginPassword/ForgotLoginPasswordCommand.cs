using MediatR;

namespace Application.Features.Users.Commands.ForgotLoginPassword;

public class ForgotLoginPasswordCommand : IRequest
{
    public string Email { get; set; } = string.Empty;
}