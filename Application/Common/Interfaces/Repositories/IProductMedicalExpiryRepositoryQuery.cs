using Domain.Entities.Medical;

namespace Application.Common.Interfaces.Repositories;

public interface IProductMedicalExpiryRepositoryQuery : IGenericRepositoryQuery<ProductMedicalExpiry>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
