using Domain.Entities.Medical;

namespace Application.Common.Interfaces.Repositories;

public interface IProductMedicalContraindicationRepositoryQuery : IGenericRepositoryQuery<ProductMedicalContraindication>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
