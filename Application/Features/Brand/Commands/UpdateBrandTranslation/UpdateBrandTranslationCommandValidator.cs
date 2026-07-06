using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Brand.Commands.UpdateBrandTranslation;

public class UpdateBrandTranslationCommandValidator
    : AbstractValidator<UpdateBrandTranslationCommand>
{
    public UpdateBrandTranslationCommandValidator()
    {
        RuleFor(x => x.BrandId)
            .NotEmpty()
            .WithErrorCode(ErrorCode.BRAND_ID_REQUIRED.Code());

        RuleFor(x => x.Language)
            .IsInEnum()
            .WithErrorCode(ErrorCode.LANGUAGE_INVALID.Code());

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithErrorCode(ErrorCode.BRAND_TRANSLATION_NAME_REQUIRED.Code())
            .MaximumLength(200)
            .WithErrorCode(ErrorCode.BRAND_TRANSLATION_NAME_TOO_LONG.Code());

        RuleFor(x => x.Description)
            .MaximumLength(4000)
            .WithErrorCode(ErrorCode.BRAND_TRANSLATION_DESCRIPTION_TOO_LONG.Code());

        RuleFor(x => x.MetaTitle)
            .MaximumLength(255)
            .WithErrorCode(ErrorCode.BRAND_TRANSLATION_METATITLE_TOO_LONG.Code());

        RuleFor(x => x.MetaDescription)
            .MaximumLength(500)
            .WithErrorCode(ErrorCode.BRAND_TRANSLATION_METADESCRIPTION_TOO_LONG.Code());
    }
}