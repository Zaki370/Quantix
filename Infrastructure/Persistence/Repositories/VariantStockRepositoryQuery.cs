using Application.Common.Interfaces.Repositories;
using Domain.Entities.Inventory;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class VariantStockRepositoryQuery : GenericRepositoryQuery<VariantStock>, IVariantStockRepositoryQuery
{
    public VariantStockRepositoryQuery(ApplicationDbContext context)
        : base(context)
    {
    }
}
