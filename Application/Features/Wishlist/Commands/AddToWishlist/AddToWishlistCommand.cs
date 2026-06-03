using MediatR;

namespace Application.Features.Wishlist.Commands.AddToWishlist;

public class AddToWishlistCommand : IRequest<bool>
{
    public Guid ProductId { get; set; }
    public Guid? ProductVariantId { get; set; }
}