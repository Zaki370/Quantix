using MediatR;

namespace Application.Features.Identity.Commands.Mfa.VerifyMfaEnrollment;

public class VerifyMfaEnrollmentCommand : IRequest<bool>
{
    public Guid DraftId { get; set; }

    public string Code { get; set; } = default!;
}