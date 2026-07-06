using Domain.Entities.Stores;

namespace Application.Common.Interfaces.Repositories;

public interface IVariantStorePriceRepositoryQuery : IGenericRepositoryQuery<VariantStorePrice>
{
    Task<bool> ExistsAsync(Guid productVariantId, Guid storeId, CancellationToken cancellationToken);
    Task<bool> ExistsOtherAsync(Guid id, Guid productVariantId, Guid storeId, CancellationToken cancellationToken);
}
