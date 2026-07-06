using Domain.Entities.Sales;
using Domain.Enums;

namespace Application.Common.Interfaces.Repositories;

public interface IOrderRepositoryCommand : IGenericRepositoryCommand<Order>
{
    Task UpdateStatusAsync(Guid orderId, OrderStatus status, CancellationToken cancellationToken = default);
}