using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.ProductVariant.Commands.UpdateProductVariant;

public class UpdateProductVariantCommandValidator
    : AbstractValidator<UpdateProductVariantCommand>
{
    public UpdateProductVariantCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.PRODUCTVARIANT_ID_REQUIRED.Code());

        RuleFor(x => x.Sku)
            .NotEmpty()
            .WithErrorCode(ErrorCode.PRODUCTVARIANT_SKU_REQUIRED.Code())
            .MaximumLength(100)
            .WithErrorCode(ErrorCode.PRODUCTVARIANT_SKU_LENGTH_INVALID.Code());

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0)
            .WithErrorCode(ErrorCode.PRODUCTVARIANT_PRICE_INVALID.Code());
    }
}
