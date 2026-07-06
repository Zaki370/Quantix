using Domain.Entities.Catalog;

namespace Application.Common.Interfaces.Repositories;

public interface IProductCollectionRepositoryQuery : IGenericRepositoryQuery<ProductCollection>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
