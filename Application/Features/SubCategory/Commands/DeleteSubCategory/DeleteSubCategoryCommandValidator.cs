using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.SubCategory.Commands.DeleteSubCategory;

public class DeleteSubCategoryCommandValidator : AbstractValidator<DeleteSubCategoryCommand>
{
    public DeleteSubCategoryCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.SUBCATEGORY_ID_REQUIRED.Code());
    }
}
