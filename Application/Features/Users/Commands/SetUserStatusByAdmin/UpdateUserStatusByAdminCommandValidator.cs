using Application.Common.Extensions;
using Application.Features.Users.Commands.UpdateUserByAdmin;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Users.Commands.SetUserStatusByAdmin;

public class UpdateUserStatusByAdminCommandValidator : AbstractValidator<UpdateUserByAdminCommand>
{
    public UpdateUserStatusByAdminCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.USER_ID_REQUIRED.Code());
    }
}
