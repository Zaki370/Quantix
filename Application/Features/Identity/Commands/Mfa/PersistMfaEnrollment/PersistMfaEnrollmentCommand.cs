using MediatR;

namespace Application.Features.Identity.Commands.Mfa.PersistMfaEnrollment;

public class PersistMfaEnrollmentCommand : IRequest<List<string>>
{
    public Guid DraftId { get; set; }
}