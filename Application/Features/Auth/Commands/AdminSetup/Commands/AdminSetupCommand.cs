using MediatR;

namespace Application.Features.Auth.Commands.AdminSetup.Commands;

public class AdminSetupCommand : IRequest<bool>
{
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Password { get; set; } = default!;
    public string PasswordRepeat { get; set; } = default!;
}

