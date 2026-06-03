using Domain.Entities;

namespace Application.Common.Interfaces.Repositories;

public interface IVariantStockMovementRepositoryQuery
    : IGenericRepositoryQuery<VariantStockMovement>
{
    Task<IReadOnlyList<VariantStockMovement>> GetByVariantAsync(Guid productVariantId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<VariantStockMovement>> GetByWarehouseAsync(Guid warehouseId, CancellationToken cancellationToken = default);
}

