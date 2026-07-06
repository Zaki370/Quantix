using Domain.Entities.Electronic;

namespace Application.Common.Interfaces.Repositories;

public interface IProductElectronicSpecificationGroupRepositoryQuery : IGenericRepositoryQuery<ProductElectronicSpecificationGroup>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
