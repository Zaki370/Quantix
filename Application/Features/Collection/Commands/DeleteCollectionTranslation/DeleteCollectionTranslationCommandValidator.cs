using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Collection.Commands.DeleteCollectionTranslation;

public class DeleteCollectionTranslationCommandValidator
    : AbstractValidator<DeleteCollectionTranslationCommand>
{
    public DeleteCollectionTranslationCommandValidator()
    {
        RuleFor(x => x.CollectionId)
            .NotEmpty()
            .WithErrorCode(ErrorCode.COLLECTION_ID_REQUIRED.Code());

        RuleFor(x => x.Language)
            .IsInEnum()
            .WithErrorCode(ErrorCode.LANGUAGE_INVALID.Code());
    }
}