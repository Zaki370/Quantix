using Domain.Entities.Sales;

namespace Application.Common.Interfaces.Repositories;

public interface IOrderRepositoryQuery : IGenericRepositoryQuery<Order>
{
    Task<Order?> GetByIdWithItemsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Order>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<string> GenerateOrderNumberAsync(CancellationToken cancellationToken = default);
}