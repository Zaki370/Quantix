using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Users.Commands.CreateInviteByAdmin;

public class CreateInviteByAdminCommandValidator : AbstractValidator<CreateInviteByAdminCommand>
{
    public CreateInviteByAdminCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithErrorCode(ErrorCode.AUTH_EMAIL_REQUIRED.Code())
            .EmailAddress()
            .WithErrorCode(ErrorCode.AUTH_EMAIL_INVALID.Code());
    }
}