using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Users.Commands.CompleteRegistrationByAdmin;

public class CompleteRegistrationByAdminCommandValidator
    : AbstractValidator<CompleteRegistrationByAdminCommand>
{
    public CompleteRegistrationByAdminCommandValidator()
    {
        RuleFor(x => x.Token)
            .NotEmpty()
            .WithErrorCode(ErrorCode.INVITE_TOKEN_REQUIRED.Code());

        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithErrorCode(ErrorCode.AUTH_FIRSTNAME_REQUIRED.Code())
            .MaximumLength(100)
            .WithErrorCode(ErrorCode.AUTH_FIRSTNAME_TOO_LONG.Code());

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithErrorCode(ErrorCode.AUTH_LASTNAME_REQUIRED.Code())
            .MaximumLength(100)
            .WithErrorCode(ErrorCode.AUTH_LASTNAME_TOO_LONG.Code());

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithErrorCode(ErrorCode.AUTH_PASSWORD_REQUIRED.Code())
            .MinimumLength(8)
            .WithErrorCode(ErrorCode.AUTH_PASSWORD_TOO_SHORT.Code())
            .MaximumLength(128)
            .WithErrorCode(ErrorCode.AUTH_PASSWORD_TOO_LONG.Code());
    }
}