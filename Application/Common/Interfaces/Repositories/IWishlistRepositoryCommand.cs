using Domain.Entities.Sales;

namespace Application.Common.Interfaces.Repositories;

public interface IWishlistRepositoryCommand : IGenericRepositoryCommand<WishlistItem>
{
    Task AddAsync(WishlistItem item, CancellationToken cancellationToken = default);
    Task RemoveAsync(Guid id, CancellationToken cancellationToken = default);
    Task RemoveByUserAndProductAsync(Guid userId, Guid productId, Guid? variantId, CancellationToken cancellationToken = default);
}