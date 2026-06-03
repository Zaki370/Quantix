using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Users.Commands.Login;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithErrorCode(ErrorCode.AUTH_EMAIL_REQUIRED.Code())
            .EmailAddress()
            .WithErrorCode(ErrorCode.AUTH_EMAIL_INVALID.Code());

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithErrorCode(ErrorCode.AUTH_PASSWORD_REQUIRED.Code());
    }
}
