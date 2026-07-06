using Domain.Entities.Medical;

namespace Application.Common.Interfaces.Repositories;

public interface IProductMedicalIndicationRepositoryQuery : IGenericRepositoryQuery<ProductMedicalIndication>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
