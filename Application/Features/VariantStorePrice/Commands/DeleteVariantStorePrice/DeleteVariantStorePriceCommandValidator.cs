using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.VariantStorePrice.Commands.DeleteVariantStorePrice;

public sealed class DeleteVariantStorePriceCommandValidator
    : AbstractValidator<DeleteVariantStorePriceCommand>
{
    public DeleteVariantStorePriceCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.VARIANTSTOREPRICE_ID_REQUIRED.Code());
    }
}
