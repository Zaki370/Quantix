using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Domain.Entities.Sales;
using MediatR;

namespace Application.Features.Wishlist.Commands.AddToWishlist;

public class AddToWishlistHandler : IRequestHandler<AddToWishlistCommand, bool>
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IWishlistRepositoryQuery _wishlistQuery;
    private readonly IWishlistRepositoryCommand _wishlistCommand;
    private readonly IUnitOfWork _unitOfWork;

    public AddToWishlistHandler(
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

    public async Task<bool> Handle(AddToWishlistCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == null)
            return false;

        // Prüfen ob bereits in Merkliste
        var exists = await _wishlistQuery.ExistsAsync(userId.Value, request.ProductId, request.ProductVariantId, cancellationToken);
        if (exists)
            return false;

        var wishlistItem = new WishlistItem
        {
            Id = Guid.NewGuid(),
            UserId = userId.Value,
            ProductId = request.ProductId,
            ProductVariantId = request.ProductVariantId
        };

        await _wishlistCommand.AddAsync(wishlistItem, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}