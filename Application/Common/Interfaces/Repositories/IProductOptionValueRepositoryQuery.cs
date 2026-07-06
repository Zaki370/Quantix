using Domain.Entities.Catalog;

namespace Application.Common.Interfaces.Repositories;

public interface IProductOptionValueRepositoryQuery : IGenericRepositoryQuery<ProductOptionValue>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
