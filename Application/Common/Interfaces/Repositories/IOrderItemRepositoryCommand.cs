using Domain.Entities.Sales;

namespace Application.Common.Interfaces.Repositories;

public interface IOrderItemRepositoryCommand : IGenericRepositoryCommand<OrderItem>
{
    Task AddRangeAsync(IEnumerable<OrderItem> items, CancellationToken cancellationToken = default);
}