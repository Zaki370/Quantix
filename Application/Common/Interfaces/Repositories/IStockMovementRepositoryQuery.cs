using Domain.Entities.Inventory;

namespace Application.Common.Interfaces.Repositories;

public interface IStockMovementRepositoryQuery : IGenericRepositoryQuery<StockMovement>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
