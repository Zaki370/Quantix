using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Category.Commands.CreateCategory;

public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryCommandValidator()
    {
        RuleFor(x => x.Language)
            .IsInEnum()
            .WithErrorCode(ErrorCode.CATEGORY_LANGUAGE_INVALID.Code());

        RuleFor(x => x.Name)
            .NotEmpty()
                .WithErrorCode(ErrorCode.CATEGORY_NAME_REQUIRED.Code())
            .MaximumLength(200)
                .WithErrorCode(ErrorCode.CATEGORY_NAME_LENGTH_INVALID.Code());

        RuleFor(x => x.Description)
            .MaximumLength(1000)
                .WithErrorCode(ErrorCode.CATEGORY_DESCRIPTION_LENGTH_INVALID.Code());

        RuleFor(x => x.MetaTitle)
            .MaximumLength(200)
                .WithErrorCode(ErrorCode.CATEGORY_METATITLE_LENGTH_INVALID.Code());

        RuleFor(x => x.MetaDescription)
            .MaximumLength(500)
                .WithErrorCode(ErrorCode.CATEGORY_METADESCRIPTION_LENGTH_INVALID.Code());

        RuleFor(x => x.Icon)
            .MaximumLength(100)
                .WithErrorCode(ErrorCode.CATEGORY_ICON_LENGTH_INVALID.Code())
            .When(x => !string.IsNullOrWhiteSpace(x.Icon));

        RuleFor(x => x.Color)
            .MaximumLength(20)
                .WithErrorCode(ErrorCode.CATEGORY_COLOR_LENGTH_INVALID.Code())
            .When(x => !string.IsNullOrWhiteSpace(x.Color));

        RuleFor(x => x.DisplayOrder)
            .GreaterThanOrEqualTo(0)
                .WithErrorCode(ErrorCode.CATEGORY_DISPLAYORDER_INVALID.Code());
    }
}