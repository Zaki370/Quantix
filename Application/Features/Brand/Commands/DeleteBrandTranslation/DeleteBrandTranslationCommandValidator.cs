using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Brand.Commands.DeleteBrandTranslation;

public class DeleteBrandTranslationCommandValidator
    : AbstractValidator<DeleteBrandTranslationCommand>
{
    public DeleteBrandTranslationCommandValidator()
    {
        RuleFor(x => x.BrandId)
            .NotEmpty()
            .WithErrorCode(ErrorCode.BRAND_ID_REQUIRED.Code());

        RuleFor(x => x.Language)
            .IsInEnum()
            .WithErrorCode(ErrorCode.LANGUAGE_INVALID.Code());
    }
}