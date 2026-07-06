using Domain.Entities.Stores;

namespace Application.Common.Interfaces.Repositories;

public interface IProductStoreRepositoryQuery : IGenericRepositoryQuery<ProductStore>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
