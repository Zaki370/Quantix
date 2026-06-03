using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.VariantStorePrice.Commands.UpdateVariantStorePrice;

public sealed class UpdateVariantStorePriceCommandValidator
    : AbstractValidator<UpdateVariantStorePriceCommand>
{
    public UpdateVariantStorePriceCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.VARIANTSTOREPRICE_ID_REQUIRED.Code());

        RuleFor(x => x.ProductVariantId)
            .NotEmpty()
            .WithErrorCode(ErrorCode.VARIANTSTOREPRICE_VARIANT_REQUIRED.Code());

        RuleFor(x => x.StoreId)
            .NotEmpty()
            .WithErrorCode(ErrorCode.VARIANTSTOREPRICE_STORE_REQUIRED.Code());

        RuleFor(x => x.Price)
            .GreaterThan(0)
            .WithErrorCode(ErrorCode.VARIANTSTOREPRICE_PRICE_INVALID.Code());

        RuleFor(x => x.CompareAtPrice)
            .GreaterThan(0)
            .When(x => x.CompareAtPrice.HasValue)
            .WithErrorCode(ErrorCode.VARIANTSTOREPRICE_COMPAREATPRICE_INVALID.Code());

        RuleFor(x => x.CostPrice)
            .GreaterThan(0)
            .When(x => x.CostPrice.HasValue)
            .WithErrorCode(ErrorCode.VARIANTSTOREPRICE_COSTPRICE_INVALID.Code());
    }
}
