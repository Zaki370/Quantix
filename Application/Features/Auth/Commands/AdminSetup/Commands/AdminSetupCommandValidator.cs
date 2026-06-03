using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Auth.Commands.AdminSetup.Commands;

public class AdminSetupCommandValidator : AbstractValidator<AdminSetupCommand>
{
    public AdminSetupCommandValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithErrorCode(ErrorCode.ADMINSETUP_FIRSTNAME_REQUIRED.Code());

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithErrorCode(ErrorCode.ADMINSETUP_LASTNAME_REQUIRED.Code());

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithErrorCode(ErrorCode.ADMINSETUP_EMAIL_REQUIRED.Code())
            .EmailAddress()
            .WithErrorCode(ErrorCode.ADMINSETUP_EMAIL_INVALID.Code());

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithErrorCode(ErrorCode.ADMINSETUP_PASSWORD_REQUIRED.Code())
            .MinimumLength(8)
            .WithErrorCode(ErrorCode.ADMINSETUP_PASSWORD_TOO_SHORT.Code());

        RuleFor(x => x.PasswordRepeat)
            .NotEmpty()
            .WithErrorCode(ErrorCode.ADMINSETUP_PASSWORD_REPEAT_REQUIRED.Code())
            .Equal(x => x.Password)
            .WithErrorCode(ErrorCode.ADMINSETUP_PASSWORDS_DO_NOT_MATCHING.Code());
    }
}