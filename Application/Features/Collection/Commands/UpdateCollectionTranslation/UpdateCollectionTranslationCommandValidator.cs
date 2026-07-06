using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Collection.Commands.UpdateCollectionTranslation;

public class UpdateCollectionTranslationCommandValidator
    : AbstractValidator<UpdateCollectionTranslationCommand>
{
    public UpdateCollectionTranslationCommandValidator()
    {
        RuleFor(x => x.CollectionId)
            .NotEmpty()
            .WithErrorCode(ErrorCode.COLLECTION_ID_REQUIRED.Code());

        RuleFor(x => x.Language)
            .IsInEnum()
            .WithErrorCode(ErrorCode.LANGUAGE_INVALID.Code());

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithErrorCode(ErrorCode.COLLECTION_TRANSLATION_NAME_REQUIRED.Code())
            .MaximumLength(200)
            .WithErrorCode(ErrorCode.COLLECTION_TRANSLATION_NAME_TOO_LONG.Code());

        RuleFor(x => x.Description)
            .MaximumLength(4000)
            .WithErrorCode(ErrorCode.COLLECTION_TRANSLATION_DESCRIPTION_TOO_LONG.Code());
    }
}