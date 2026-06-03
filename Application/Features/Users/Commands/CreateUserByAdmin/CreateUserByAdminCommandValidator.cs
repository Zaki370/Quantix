using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Users.Commands.CreateUserByAdmin;

public class CreateUserByAdminCommandValidator : AbstractValidator<CreateUserByAdminCommand>
{
    public CreateUserByAdminCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithErrorCode(ErrorCode.USER_EMAIL_REQUIRED.Code())
            .EmailAddress()
            .WithErrorCode(ErrorCode.USER_EMAIL_INVALID.Code())
            .MaximumLength(255)
            .WithErrorCode(ErrorCode.USER_EMAIL_LENGTH_INVALID.Code());

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithErrorCode(ErrorCode.USER_PASSWORD_REQUIRED.Code());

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
    }
}
