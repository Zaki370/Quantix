using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Identity.Commands.Mfa.VerifyMfaEnrollment;

public class VerifyMfaEnrollmentCommandValidator
    : AbstractValidator<VerifyMfaEnrollmentCommand>
{
    public VerifyMfaEnrollmentCommandValidator()
    {
        RuleFor(x => x.DraftId)
            .NotEmpty()
                .WithErrorCode(ErrorCode.MFA_DRAFT_ID_REQUIRED.Code());

        RuleFor(x => x.Code)
            .NotEmpty()
                .WithErrorCode(ErrorCode.MFA_CODE_REQUIRED.Code())
            .Length(6)
                .WithErrorCode(ErrorCode.MFA_CODE_INVALID.Code());
    }
}