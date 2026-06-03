using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Users.Commands.ChangePassword;

public class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordCommandValidator()
    {
        RuleFor(x => x.CurrentPassword)
            .NotEmpty()
            .WithErrorCode(ErrorCode.AUTH_CURRENTPASSWORD_REQUIRED.Code());

        RuleFor(x => x.NewPassword)
            .NotEmpty()
            .WithErrorCode(ErrorCode.AUTH_NEWPASSWORD_REQUIRED.Code())
            .MinimumLength(6)
            .WithErrorCode(ErrorCode.AUTH_NEWPASSWORD_TOO_SHORT.Code())
            .MaximumLength(100)
            .WithErrorCode(ErrorCode.AUTH_NEWPASSWORD_TOO_LONG.Code())
            .NotEqual(x => x.CurrentPassword)
            .WithErrorCode(ErrorCode.AUTH_NEWPASSWORD_SAME_AS_CURRENT.Code());
    }
}