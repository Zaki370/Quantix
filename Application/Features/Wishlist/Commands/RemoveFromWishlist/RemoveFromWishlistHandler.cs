using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.Wishlist.Commands.RemoveFromWishlist;

public class RemoveFromWishlistHandler : IRequestHandler<RemoveFromWishlistCommand, bool>
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IWishlistRepositoryQuery _wishlistQuery;
    private readonly IWishlistRepositoryCommand _wishlistCommand;
    private readonly IUnitOfWork _unitOfWork;

    public RemoveFromWishlistHandler(
        ICurrentUserService currentUserService,
        IWishlistRepositoryQuery wishlistQuery,
        IWishlistRepositoryCommand wishlistCommand,
        IUnitOfWork unitOfWork)
    {
        _currentUserService = currentUserService;
        _wishlistQuery = wishlistQuery;
        _wishlistCommand = wishlistCommand;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(RemoveFromWishlistCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == null)
            throw new UnauthorizedException(ErrorCode.USER_NOT_AUTHORIZED);

        if (request.WishlistItemId.HasValue)
        {
            // Prüfen ob die ID als ProductId existiert
            var existsAsProduct = await _wishlistQuery.ExistsByUserAndProductAsync(
                userId.Value,
                request.WishlistItemId.Value,
                request.ProductVariantId,
                cancellationToken);

            if (existsAsProduct)
            {
                // Es ist eine ProductId
                await _wishlistCommand.RemoveByUserAndProductAsync(
                    userId.Value,
                    request.WishlistItemId.Value,
                    request.ProductVariantId,
                    cancellationToken);
            }
            else
            {
                // Es ist eine WishlistItemId
                await _wishlistCommand.RemoveAsync(request.WishlistItemId.Value, cancellationToken);
            }
        }
        else if (request.ProductId.HasValue)
        {
            await _wishlistCommand.RemoveByUserAndProductAsync(
                userId.Value,
                request.ProductId.Value,
                request.ProductVariantId,
                cancellationToken);
        }
        else
        {
            return false;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}