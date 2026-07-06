using Application.Common.Interfaces.Repositories;
using Domain.Entities.Inventory;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class WarehouseRepositoryCommand : GenericRepositoryCommand<Warehouse>, IWarehouseRepositoryCommand
{
    public WarehouseRepositoryCommand(ApplicationDbContext context)
        : base(context)
    {
    }
}