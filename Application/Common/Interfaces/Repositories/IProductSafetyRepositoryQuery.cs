using Domain.Entities.Safety;

namespace Application.Common.Interfaces.Repositories;

public interface IProductSafetyRepositoryQuery : IGenericRepositoryQuery<ProductSafety>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
