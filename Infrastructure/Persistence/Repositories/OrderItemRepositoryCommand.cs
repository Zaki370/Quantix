using Microsoft.EntityFrameworkCore;
using Application.Common.Interfaces.Repositories;
using Infrastructure.Persistence.Context;
using Domain.Entities.Sales;

namespace Infrastructure.Persistence.Repositories;

public class OrderItemRepositoryCommand : GenericRepositoryCommand<OrderItem>, IOrderItemRepositoryCommand
{
    public OrderItemRepositoryCommand(ApplicationDbContext context) : base(context)
    {
    }

    public async Task AddRangeAsync(IEnumerable<OrderItem> items, CancellationToken cancellationToken = default)
    {
        await _dbSet.AddRangeAsync(items, cancellationToken);
    }
}