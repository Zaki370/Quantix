using Application.Common.Interfaces.Repositories;
using Domain.Entities.Inventory;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class VariantStockMovementRepositoryCommand
    : GenericRepositoryCommand<VariantStockMovement>, IVariantStockMovementRepositoryCommand
{
    public VariantStockMovementRepositoryCommand(ApplicationDbContext db) : base(db)
    {
    }
}
