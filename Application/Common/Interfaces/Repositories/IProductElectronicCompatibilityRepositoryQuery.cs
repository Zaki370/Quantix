using Domain.Entities.Electronic;

namespace Application.Common.Interfaces.Repositories;

public interface IProductElectronicCompatibilityRepositoryQuery : IGenericRepositoryQuery<ProductElectronicCompatibility>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
