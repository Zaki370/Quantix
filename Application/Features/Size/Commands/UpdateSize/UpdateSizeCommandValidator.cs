using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Size.Commands.UpdateSize;

public class UpdateSizeCommandValidator : AbstractValidator<UpdateSizeCommand>
{
    public UpdateSizeCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.SIZE_ID_REQUIRED.Code());

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithErrorCode(ErrorCode.SIZE_NAME_REQUIRED.Code())
            .MaximumLength(50)
            .WithErrorCode(ErrorCode.SIZE_NAME_LENGTH_INVALID.Code());

        RuleFor(x => x.SortOrder)
            .GreaterThanOrEqualTo(0)
            .WithErrorCode(ErrorCode.SIZE_SORTORDER_INVALID.Code());

        RuleFor(x => x.Category)
            .MaximumLength(100)
            .When(x => x.Category != null)
            .WithErrorCode(ErrorCode.SIZE_CATEGORY_LENGTH_INVALID.Code());
    }
}
