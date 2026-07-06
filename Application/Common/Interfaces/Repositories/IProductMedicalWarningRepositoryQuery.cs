using Domain.Entities.Medical;

namespace Application.Common.Interfaces.Repositories;

public interface IProductMedicalWarningRepositoryQuery : IGenericRepositoryQuery<ProductMedicalWarning>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
