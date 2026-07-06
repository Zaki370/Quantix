using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Category.Commands.DeleteCategoryTranslation;

public class DeleteCategoryTranslationCommandValidator
    : AbstractValidator<DeleteCategoryTranslationCommand>
{
    public DeleteCategoryTranslationCommandValidator()
    {
        RuleFor(x => x.CategoryId)
            .NotEmpty()
            .WithErrorCode(ErrorCode.CATEGORY_ID_REQUIRED.Code());

        RuleFor(x => x.Language)
            .IsInEnum()
            .WithErrorCode(ErrorCode.LANGUAGE_INVALID.Code());
    }
}