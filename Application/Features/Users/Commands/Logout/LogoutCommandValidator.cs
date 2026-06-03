using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Users.Commands.Logout;

public sealed class LogoutCommandValidator : AbstractValidator<LogoutCommand>
{
    public LogoutCommandValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty()
            .WithErrorCode(ErrorCode.AUTH_REFRESHTOKEN_REQUIRED.Code());
    }
}
