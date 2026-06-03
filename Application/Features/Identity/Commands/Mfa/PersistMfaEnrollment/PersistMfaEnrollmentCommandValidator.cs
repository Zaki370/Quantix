using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Identity.Commands.Mfa.PersistMfaEnrollment;

public class PersistMfaEnrollmentCommandValidator
    : AbstractValidator<PersistMfaEnrollmentCommand>
{
    public PersistMfaEnrollmentCommandValidator()
    {
        RuleFor(x => x.DraftId)
            .NotEmpty()
                .WithErrorCode(ErrorCode.MFA_DRAFT_ID_REQUIRED.Code());
    }
}