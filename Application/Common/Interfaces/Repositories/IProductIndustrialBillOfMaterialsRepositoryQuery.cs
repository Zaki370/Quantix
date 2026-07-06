using Domain.Entities.Industrial;

namespace Application.Common.Interfaces.Repositories;

public interface IProductIndustrialBillOfMaterialsRepositoryQuery : IGenericRepositoryQuery<ProductIndustrialBillOfMaterials>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
