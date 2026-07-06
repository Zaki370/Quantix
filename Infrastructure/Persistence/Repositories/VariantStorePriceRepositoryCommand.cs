using Application.Common.Interfaces.Repositories;
using Domain.Entities.Stores;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class VariantStorePriceRepositoryCommand
    : GenericRepositoryCommand<VariantStorePrice>, IVariantStorePriceRepositoryCommand
{
    public VariantStorePriceRepositoryCommand(ApplicationDbContext context)
        : base(context)
    {
    }
}
