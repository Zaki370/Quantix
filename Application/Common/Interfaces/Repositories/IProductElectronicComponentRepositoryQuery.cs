using Domain.Entities.Electronic;

namespace Application.Common.Interfaces.Repositories;

public interface IProductElectronicComponentRepositoryQuery : IGenericRepositoryQuery<ProductElectronicComponent>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
