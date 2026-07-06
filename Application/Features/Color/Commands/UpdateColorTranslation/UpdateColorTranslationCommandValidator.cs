using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Color.Commands.UpdateColorTranslation;

public class UpdateColorTranslationCommandValidator
    : AbstractValidator<UpdateColorTranslationCommand>
{
    public UpdateColorTranslationCommandValidator()
    {
        RuleFor(x => x.ColorId)
            .NotEmpty()
            .WithErrorCode(ErrorCode.COLOR_ID_REQUIRED.Code());

        RuleFor(x => x.Language)
            .IsInEnum()
            .WithErrorCode(ErrorCode.LANGUAGE_INVALID.Code());

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithErrorCode(ErrorCode.COLOR_TRANSLATION_NAME_REQUIRED.Code())
            .MaximumLength(200)
            .WithErrorCode(ErrorCode.COLOR_TRANSLATION_NAME_TOO_LONG.Code());

        RuleFor(x => x.Description)
            .MaximumLength(4000)
            .WithErrorCode(ErrorCode.COLOR_TRANSLATION_DESCRIPTION_TOO_LONG.Code());
    }
}