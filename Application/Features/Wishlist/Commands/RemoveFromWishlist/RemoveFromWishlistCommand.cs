using MediatR;

namespace Application.Features.Wishlist.Commands.RemoveFromWishlist;

public class RemoveFromWishlistCommand : IRequest<bool>
{
    public Guid? WishlistItemId { get; set; }
    public Guid? ProductId { get; set; }
    public Guid? ProductVariantId { get; set; }
}