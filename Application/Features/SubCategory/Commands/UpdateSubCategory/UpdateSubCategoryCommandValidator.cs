using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.SubCategory.Commands.UpdateSubCategory;

public class UpdateSubCategoryCommandValidator : AbstractValidator<UpdateSubCategoryCommand>
{
    public UpdateSubCategoryCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.SUBCATEGORY_ID_REQUIRED.Code());

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithErrorCode(ErrorCode.SUBCATEGORY_NAME_REQUIRED.Code())
            .MaximumLength(100)
            .WithErrorCode(ErrorCode.SUBCATEGORY_NAME_LENGTH_INVALID.Code());

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .WithErrorCode(ErrorCode.SUBCATEGORY_DESCRIPTION_LENGTH_INVALID.Code());

        RuleFor(x => x.DisplayOrder)
            .GreaterThanOrEqualTo(0)
            .WithErrorCode(ErrorCode.SUBCATEGORY_DISPLAYORDER_INVALID.Code());
    }
}
