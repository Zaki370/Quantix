using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Identity.Commands.Mfa.StartMfaEnrollment;

public class StartMfaEnrollmentCommandValidator
    : AbstractValidator<StartMfaEnrollmentCommand>
{
    public StartMfaEnrollmentCommandValidator()
    {
        // MFA method must be a recognised, non-None value.
        RuleFor(x => x.Method)
            .Must(m => m == MfaMethod.Authenticator || m == MfaMethod.Email)
                .WithErrorCode(ErrorCode.MFA_METHOD_INVALID.Code());

        // Case 1 (seed bootstrap): UserId is null so FirstName/LastName/Email/Password
        // are required to create the new admin account.
        // Cases 2 & 3: UserId is provided; these fields are ignored during persist.
        // We still validate them when present so the draft is internally consistent.

        When(x => x.UserId == null, () =>
        {
            RuleFor(x => x.FirstName)
                .NotEmpty()
                    .WithErrorCode(ErrorCode.USER_FIRSTNAME_REQUIRED.Code())
                .MaximumLength(100)
                    .WithErrorCode(ErrorCode.USER_FIRSTNAME_LENGTH_INVALID.Code());

            RuleFor(x => x.LastName)
                .NotEmpty()
                    .WithErrorCode(ErrorCode.USER_LASTNAME_REQUIRED.Code())
                .MaximumLength(100)
                    .WithErrorCode(ErrorCode.USER_LASTNAME_LENGTH_INVALID.Code());

            RuleFor(x => x.Email)
                .NotEmpty()
                    .WithErrorCode(ErrorCode.USER_EMAIL_REQUIRED.Code())
                .EmailAddress()
                    .WithErrorCode(ErrorCode.USER_EMAIL_INVALID.Code())
                .MaximumLength(256)
                    .WithErrorCode(ErrorCode.USER_EMAIL_LENGTH_INVALID.Code());

            RuleFor(x => x.Password)
                .NotEmpty()
                    .WithErrorCode(ErrorCode.USER_PASSWORD_REQUIRED.Code())
                .MinimumLength(8)
                    .WithErrorCode(ErrorCode.PASSWORD_TOO_SHORT.Code());
        });
    }
}
