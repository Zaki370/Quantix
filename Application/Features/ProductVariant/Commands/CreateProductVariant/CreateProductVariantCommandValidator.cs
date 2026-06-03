namespace Application.Features.ProductVariant.Commands.CreateProductVariant;

using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

public class CreateProductVariantCommandValidator
    : AbstractValidator<CreateProductVariantCommand>
{
    public CreateProductVariantCommandValidator()
    {
        RuleFor(x => x.ProductId)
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
