using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Users.Commands.ForgotLoginPassword;

public class ForgotLoginPasswordCommandValidator : AbstractValidator<ForgotLoginPasswordCommand>
{
    public ForgotLoginPasswordCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithErrorCode(ErrorCode.AUTH_EMAIL_REQUIRED.Code())
            .EmailAddress()
            .WithErrorCode(ErrorCode.AUTH_EMAIL_INVALID.Code());
    }
}
