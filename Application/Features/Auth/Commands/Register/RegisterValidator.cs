using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Auth.Commands.Register;

public class RegisterValidator : AbstractValidator<RegisterCommand>
{
    public RegisterValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithErrorCode(ErrorCode.AUTH_EMAIL_REQUIRED.Code())
            .EmailAddress()
            .WithErrorCode(ErrorCode.AUTH_EMAIL_INVALID.Code())
            .MaximumLength(255)
            .WithErrorCode(ErrorCode.AUTH_EMAIL_TOO_LONG.Code());

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithErrorCode(ErrorCode.AUTH_PASSWORD_REQUIRED.Code())
            .MinimumLength(6)
            .WithErrorCode(ErrorCode.AUTH_PASSWORD_TOO_SHORT.Code())
            .MaximumLength(100)
            .WithErrorCode(ErrorCode.AUTH_PASSWORD_TOO_LONG.Code());

        RuleFor(x => x.FirstName)
            .MaximumLength(100)
            .WithErrorCode(ErrorCode.AUTH_FIRSTNAME_TOO_LONG.Code());

        RuleFor(x => x.LastName)
            .MaximumLength(100)
            .WithErrorCode(ErrorCode.AUTH_LASTNAME_TOO_LONG.Code());

        RuleFor(x => x.PhoneNumber)
            .MaximumLength(20)
            .WithErrorCode(ErrorCode.AUTH_PHONENUMBER_TOO_LONG.Code())
            .Matches(@"^\+?[0-9\s\-]+$")
            .When(x => !string.IsNullOrEmpty(x.PhoneNumber))
            .WithErrorCode(ErrorCode.AUTH_PHONENUMBER_INVALID.Code());
    }
}
