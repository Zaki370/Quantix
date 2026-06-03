using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.VariantTierPrice.Commands.UpdateVariantTierPrice;

public sealed class UpdateVariantTierPriceCommandValidator
    : AbstractValidator<UpdateVariantTierPriceCommand>
{
    public UpdateVariantTierPriceCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.VARIANTTIERPRICE_ID_REQUIRED.Code());

        RuleFor(x => x.ProductVariantId)
            .NotEmpty()
            .WithErrorCode(ErrorCode.VARIANTTIERPRICE_VARIANT_REQUIRED.Code());

        RuleFor(x => x.Price)
            .GreaterThan(0)
            .WithErrorCode(ErrorCode.VARIANTTIERPRICE_PRICE_INVALID.Code());

        RuleFor(x => x.MinQuantity)
            .GreaterThan(0)
            .WithErrorCode(ErrorCode.VARIANTTIERPRICE_MINQUANTITY_INVALID.Code());
    }
}
