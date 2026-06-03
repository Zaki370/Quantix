using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Settings.Commands.UpdateSettings;

public sealed class UpdateSettingsCommandValidator : AbstractValidator<UpdateSettingsCommand>
{
    public UpdateSettingsCommandValidator()
    {
        RuleFor(x => x.Key)
            .NotEmpty()
            .WithErrorCode(ErrorCode.SETTINGS_KEY_REQUIRED.Code());

        RuleFor(x => x.Value)
            .NotEmpty()
            .WithErrorCode(ErrorCode.SETTINGS_VALUE_REQUIRED.Code());
    }
}
