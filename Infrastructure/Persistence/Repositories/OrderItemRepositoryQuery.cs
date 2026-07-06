using Microsoft.EntityFrameworkCore;
using Application.Common.Interfaces.Repositories;
using Infrastructure.Persistence.Context;
using Domain.Entities.Sales;

namespace Infrastructure.Persistence.Repositories;

public class OrderItemRepositoryQuery : GenericRepositoryQuery<OrderItem>, IOrderItemRepositoryQuery
{
    public OrderItemRepositoryQuery(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<OrderItem>> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        return await Query
            .Where(i => i.OrderId == orderId)
            .ToListAsync(cancellationToken);
    }
}