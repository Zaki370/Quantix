using Domain.Entities.Medical;

namespace Application.Common.Interfaces.Repositories;

public interface IProductMedicalSideEffectRepositoryQuery : IGenericRepositoryQuery<ProductMedicalSideEffect>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
