using Domain.Enums;
using MediatR;

namespace Application.Features.Identity.Commands.Mfa.StartMfaEnrollment;

public class StartMfaEnrollmentCommand : IRequest<StartMfaEnrollmentResponse>
{
    public Guid? UserId { get; set; } = null;
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Password { get; set; } = default!;

    public MfaMethod Method { get; set; }
}