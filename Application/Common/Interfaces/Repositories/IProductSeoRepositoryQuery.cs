using Domain.Entities.Catalog;

namespace Application.Common.Interfaces.Repositories;

public interface IProductSeoRepositoryQuery : IGenericRepositoryQuery<ProductSeo>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
