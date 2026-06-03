using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Wishlist.Commands.AddToWishlist;

public sealed class AddToWishlistCommandValidator
    : AbstractValidator<AddToWishlistCommand>
{
    public AddToWishlistCommandValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty()
            .WithErrorCode(ErrorCode.WISHLIST_PRODUCTID_REQUIRED.Code());

        RuleFor(x => x.ProductVariantId)
            .NotEmpty()
            .WithErrorCode(ErrorCode.WISHLIST_VARIANTID_REQUIRED.Code());
    }
}
