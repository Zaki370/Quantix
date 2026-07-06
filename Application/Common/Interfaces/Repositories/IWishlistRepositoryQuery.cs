using Domain.Entities.Sales;

namespace Application.Common.Interfaces.Repositories;

public interface IWishlistRepositoryQuery : IGenericRepositoryQuery<WishlistItem>
{
    Task<List<WishlistItem>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<WishlistItem?> GetByUserAndProductAsync(Guid userId, Guid productId, Guid? variantId, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid userId, Guid productId, Guid? variantId, CancellationToken cancellationToken = default);
    Task<bool> ExistsByUserAndProductAsync(Guid userId, Guid productId, Guid? productVariantId, CancellationToken cancellationToken = default);
}