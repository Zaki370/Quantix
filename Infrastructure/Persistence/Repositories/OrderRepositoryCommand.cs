using Microsoft.EntityFrameworkCore;
using Domain.Enums;
using Application.Common.Interfaces.Repositories;
using Infrastructure.Persistence.Context;
using Domain.Entities.Sales;

namespace Infrastructure.Persistence.Repositories;

public class OrderRepositoryCommand : GenericRepositoryCommand<Order>, IOrderRepositoryCommand
{
    public OrderRepositoryCommand(ApplicationDbContext context) : base(context)
    {
    }

    public async Task UpdateStatusAsync(Guid orderId, OrderStatus status, CancellationToken cancellationToken = default)
    {
        var order = await _dbSet.FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);
        if (order != null)
        {
            order.Status = status;
            order.UpdatedAt = DateTime.UtcNow;

            switch (status)
            {
                case OrderStatus.Paid:
                    order.PaidAt = DateTime.UtcNow;
                    break;
                case OrderStatus.Shipped:
                    order.ShippedAt = DateTime.UtcNow;
                    break;
                case OrderStatus.Delivered:
                    order.DeliveredAt = DateTime.UtcNow;
                    break;
                case OrderStatus.Cancelled:
                    order.CancelledAt = DateTime.UtcNow;
                    break;
            }

            _dbSet.Update(order);
        }
    }
}