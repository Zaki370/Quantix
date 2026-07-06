using Domain.Entities.Medical;

namespace Application.Common.Interfaces.Repositories;

public interface IProductMedicalBatchRepositoryQuery : IGenericRepositoryQuery<ProductMedicalBatch>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
