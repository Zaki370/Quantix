using Domain.Entities.Catalog;

namespace Application.Common.Interfaces.Repositories;

public interface IProductTagRepositoryQuery : IGenericRepositoryQuery<ProductTag>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
