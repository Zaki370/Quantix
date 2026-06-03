using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Users.Commands.ResetLoginPassword;

public class ResetLoginPasswordValidator : AbstractValidator<ResetLoginPasswordCommand>
{
    public ResetLoginPasswordValidator()
    {        
        RuleFor(x => x.Token)
            .NotEmpty()
            .WithErrorCode(ErrorCode.AUTH_TOKEN_REQUIRED.Code());

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithErrorCode(ErrorCode.AUTH_PASSWORD_REQUIRED.Code())
            .MinimumLength(6)
            .WithErrorCode(ErrorCode.AUTH_PASSWORD_TOO_SHORT.Code())
            .MaximumLength(100)
            .WithErrorCode(ErrorCode.AUTH_PASSWORD_TOO_LONG.Code());
    }
}