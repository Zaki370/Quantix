using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Dtos;
using MediatR;

namespace Application.Features.Wishlist.Queries.GetWishlist;

public class GetWishlistHandler : IRequestHandler<GetWishlistQuery, List<WishlistItemDto>>
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IWishlistRepositoryQuery _wishlistQuery;

    public GetWishlistHandler(
        ICurrentUserService currentUserService,
        IWishlistRepositoryQuery wishlistQuery)
    {
        _currentUserService = currentUserService;
        _wishlistQuery = wishlistQuery;
    }

    public async Task<List<WishlistItemDto>> Handle(GetWishlistQuery request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    //public async Task<List<WishlistItemDto>> Handle(GetWishlistQuery request, CancellationToken cancellationToken)
    //{
    //    var userId = _currentUserService.UserId;
    //    if (userId == null)
    //        return new List<WishlistItemDto>();

    //    var items = await _wishlistQuery.GetByUserIdAsync(userId.Value, cancellationToken);

    //    return items.Select(item => new WishlistItemDto
    //    {
    //        Id = item.Id,
    //        ProductId = item.ProductId,
    //        ProductName = item.Product.Name,
    //        ProductImageUrl = item.Product.MainImageUrl,
    //        ProductVariantId = item.ProductVariantId,
    //        VariantSize = item.ProductVariant?.Size,
    //        Price = item.ProductVariant != null
    //            ? item.ProductVariant.Price
    //            : (item.Product.Variants.FirstOrDefault()?.Price ?? 0),
    //        CreatedAt = item.CreatedAt
    //    }).ToList();
    //}
}