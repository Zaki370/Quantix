using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Admin.Commands.UpdateIdleTimeout;

public sealed class UpdateIdleTimeoutCommandValidator : AbstractValidator<UpdateIdleTimeoutCommand>
{
    public UpdateIdleTimeoutCommandValidator()
    {
        RuleFor(x => x.Minutes)
            .NotEmpty()
            .WithErrorCode(ErrorCode.SETTINGS_IDLE_TIMEOUT_REQUIRED.Code())
            .GreaterThan(0)
            .WithErrorCode(ErrorCode.SETTINGS_IDLE_TIMEOUT_INVALID.Code())
            .LessThanOrEqualTo(1440)
            .WithErrorCode(ErrorCode.SETTINGS_IDLE_TIMEOUT_TOO_LARGE.Code());
    }
}
