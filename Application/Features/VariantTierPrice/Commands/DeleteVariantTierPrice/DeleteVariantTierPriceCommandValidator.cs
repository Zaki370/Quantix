using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.VariantTierPrice.Commands.DeleteVariantTierPrice;

public sealed class DeleteVariantTierPriceCommandValidator
    : AbstractValidator<DeleteVariantTierPriceCommand>
{
    public DeleteVariantTierPriceCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.VARIANTTIERPRICE_ID_REQUIRED.Code());
    }
}
