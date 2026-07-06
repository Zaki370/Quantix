using Domain.Entities.Sales;

namespace Application.Common.Interfaces.Repositories;

public interface IOrderItemRepositoryQuery : IGenericRepositoryQuery<OrderItem>
{
    Task<IReadOnlyList<OrderItem>> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken = default);
}