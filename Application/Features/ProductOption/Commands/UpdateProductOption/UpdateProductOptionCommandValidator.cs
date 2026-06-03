using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.ProductOption.Commands.UpdateProductOption;

public sealed class UpdateProductOptionCommandValidator
    : AbstractValidator<UpdateProductOptionCommand>
{
    public UpdateProductOptionCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.PRODUCTOPTION_ID_REQUIRED.Code());

        RuleFor(x => x.Language)
            .IsInEnum()
            .WithErrorCode(ErrorCode.PRODUCTOPTION_LANGUAGE_INVALID.Code());

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithErrorCode(ErrorCode.PRODUCTOPTION_NAME_REQUIRED.Code())
            .MaximumLength(200)
            .WithErrorCode(ErrorCode.PRODUCTOPTION_NAME_LENGTH_INVALID.Code());

        RuleFor(x => x.Values)
            .NotNull()
            .WithErrorCode(ErrorCode.PRODUCTOPTION_VALUES_REQUIRED.Code())
            .Must(v => v.Count > 0)
            .WithErrorCode(ErrorCode.PRODUCTOPTION_VALUES_REQUIRED.Code());

        RuleForEach(x => x.Values)
            .SetValidator(new UpdateProductOptionValueDtoValidator());
    }
}
