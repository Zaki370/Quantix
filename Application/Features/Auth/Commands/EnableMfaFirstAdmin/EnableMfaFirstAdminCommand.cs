using Application.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Auth.Commands.EnableMfaFirstAdmin;

public class EnableMfaFirstAdminCommand : IRequest<MfaSetupDto>
{
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Password { get; set; } = default!;
    public string? Code { get; set; }
    public MfaMethod Method { get; set; } = MfaMethod.Authenticator;
}
