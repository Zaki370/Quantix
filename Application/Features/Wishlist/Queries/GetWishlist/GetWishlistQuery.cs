using MediatR;
using Application.Dtos;

namespace Application.Features.Wishlist.Queries.GetWishlist;

public class GetWishlistQuery : IRequest<List<WishlistItemDto>>
{
}