using Domain.Entities.Electronic;

namespace Application.Common.Interfaces.Repositories;

public interface IProductElectronicSpecificationRepositoryQuery : IGenericRepositoryQuery<ProductElectronicSpecification>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
