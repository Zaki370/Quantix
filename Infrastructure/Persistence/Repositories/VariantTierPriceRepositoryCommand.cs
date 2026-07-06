using Application.Common.Interfaces.Repositories;
using Domain.Entities.Stores;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class VariantTierPriceRepositoryCommand
    : GenericRepositoryCommand<VariantTierPrice>, IVariantTierPriceRepositoryCommand
{
    public VariantTierPriceRepositoryCommand(ApplicationDbContext context)
        : base(context)
    {
    }
}
