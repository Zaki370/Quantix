using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Auth.Commands.EnableMfaFirstAdmin;

public class EnableMfaFirstAdminCommandValidator : AbstractValidator<EnableMfaFirstAdminCommand>
{
    public EnableMfaFirstAdminCommandValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithErrorCode(ErrorCode.USER_FIRSTNAME_REQUIRED.Code());

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithErrorCode(ErrorCode.USER_LASTNAME_REQUIRED.Code());

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithErrorCode(ErrorCode.USER_EMAIL_REQUIRED.Code())
            .EmailAddress()
            .WithErrorCode(ErrorCode.USER_EMAIL_INVALID.Code());

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithErrorCode(ErrorCode.USER_PASSWORD_REQUIRED.Code());

        RuleFor(x => x.Method)
            .IsInEnum()
            .WithErrorCode(ErrorCode.USER_INVALID_MFA_METHOD.Code());
    }
}