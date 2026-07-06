using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Color.Commands.DeleteColorTranslation;

public class DeleteColorTranslationCommandValidator
    : AbstractValidator<DeleteColorTranslationCommand>
{
    public DeleteColorTranslationCommandValidator()
    {
        RuleFor(x => x.ColorId)
            .NotEmpty()
            .WithErrorCode(ErrorCode.COLOR_ID_REQUIRED.Code());

        RuleFor(x => x.Language)
            .IsInEnum()
            .WithErrorCode(ErrorCode.LANGUAGE_INVALID.Code());
    }
}