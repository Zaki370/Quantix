using Domain.Entities.Medical;

namespace Application.Common.Interfaces.Repositories;

public interface IProductMedicalStrengthRepositoryQuery : IGenericRepositoryQuery<ProductMedicalStrength>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
