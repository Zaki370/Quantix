using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Admin.Commands.SaveSettings;

public sealed class SaveSettingsCommandValidator : AbstractValidator<SaveSettingsCommand>
{
    public SaveSettingsCommandValidator()
    {
        RuleFor(x => x.Key)
            .NotEmpty()
            .WithErrorCode(ErrorCode.SETTINGS_KEY_REQUIRED.Code());

        RuleFor(x => x.Value)
            .NotEmpty()
            .WithErrorCode(ErrorCode.SETTINGS_VALUE_REQUIRED.Code());
    }
}
