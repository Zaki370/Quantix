using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Wishlist.Commands.RemoveFromWishlist;

public sealed class RemoveFromWishlistCommandValidator
    : AbstractValidator<RemoveFromWishlistCommand>
{
    public RemoveFromWishlistCommandValidator()
    {
        // Mindestens eine ID muss gesetzt sein
        RuleFor(x => x)
            .Must(x => x.WishlistItemId.HasValue || x.ProductId.HasValue)
            .WithErrorCode(ErrorCode.WISHLIST_REMOVE_ID_REQUIRED.Code());

        RuleFor(x => x.WishlistItemId)
            .NotEmpty()
            .When(x => !x.ProductId.HasValue)
            .WithErrorCode(ErrorCode.WISHLIST_WISHLISTITEMID_REQUIRED.Code());

        RuleFor(x => x.ProductId)
            .NotEmpty()
            .When(x => !x.WishlistItemId.HasValue)
            .WithErrorCode(ErrorCode.WISHLIST_PRODUCTID_REQUIRED.Code());
    }
}
