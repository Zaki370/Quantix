using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Category.Commands.DeleteCategory;

public class DeleteCategoryCommandValidator : AbstractValidator<DeleteCategoryCommand>
{
    public DeleteCategoryCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.CATEGORY_ID_REQUIRED.Code());
    }
}
