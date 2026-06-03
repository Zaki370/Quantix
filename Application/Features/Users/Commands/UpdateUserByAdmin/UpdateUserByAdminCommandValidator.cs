using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Users.Commands.UpdateUserByAdmin;

public class UpdateUserByAdminCommandValidator : AbstractValidator<UpdateUserByAdminCommand>
{
    public UpdateUserByAdminCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.USER_ID_REQUIRED.Code());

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

        RuleFor(x => x.Role)
            .IsInEnum()
            .WithErrorCode(ErrorCode.USER_ROLE_INVALID.Code());

        // Passwort nur validieren wenn angegeben
        RuleFor(x => x.NewPassword)
            .MinimumLength(8)
            .WithErrorCode(ErrorCode.USER_PASSWORD_TOO_SHORT.Code())
            .When(x => !string.IsNullOrWhiteSpace(x.NewPassword));
    }
}
