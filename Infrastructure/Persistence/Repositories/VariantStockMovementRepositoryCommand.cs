using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class VariantStockMovementRepositoryCommand
    : GenericRepositoryCommand<VariantStockMovement>, IVariantStockMovementRepositoryCommand
{
    public VariantStockMovementRepositoryCommand(ApplicationDbContext db) : base(db)
    {
    }
}
