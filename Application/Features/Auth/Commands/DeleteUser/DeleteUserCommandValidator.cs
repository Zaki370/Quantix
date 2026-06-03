using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Auth.Commands.DeleteUser;

public sealed class DeleteUserCommandValidator : AbstractValidator<DeleteUserCommand>
{
    public DeleteUserCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithErrorCode(ErrorCode.USER_ID_REQUIRED.Code());
    }
}
