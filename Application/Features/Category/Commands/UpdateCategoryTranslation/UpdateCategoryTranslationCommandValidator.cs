using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Category.Commands.UpdateCategoryTranslation;

public class UpdateCategoryTranslationCommandValidator
    : AbstractValidator<UpdateCategoryTranslationCommand>
{
    public UpdateCategoryTranslationCommandValidator()
    {
        RuleFor(x => x.CategoryId)
            .NotEmpty()
            .WithErrorCode(ErrorCode.CATEGORY_ID_REQUIRED.Code());

        RuleFor(x => x.Language)
            .IsInEnum()
            .WithErrorCode(ErrorCode.LANGUAGE_INVALID.Code());

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithErrorCode(ErrorCode.CATEGORY_TRANSLATION_NAME_REQUIRED.Code())
            .MaximumLength(200)
            .WithErrorCode(ErrorCode.CATEGORY_TRANSLATION_NAME_TOO_LONG.Code());

        RuleFor(x => x.Description)
            .MaximumLength(4000)
            .WithErrorCode(ErrorCode.CATEGORY_TRANSLATION_DESCRIPTION_TOO_LONG.Code());

        RuleFor(x => x.MetaTitle)
            .MaximumLength(255)
            .WithErrorCode(ErrorCode.CATEGORY_TRANSLATION_METATITLE_TOO_LONG.Code());

        RuleFor(x => x.MetaDescription)
            .MaximumLength(500)
            .WithErrorCode(ErrorCode.CATEGORY_TRANSLATION_METADESCRIPTION_TOO_LONG.Code());
    }
}