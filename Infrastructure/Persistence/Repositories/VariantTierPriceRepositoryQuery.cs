using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class VariantTierPriceRepositoryQuery : GenericRepositoryQuery<VariantTierPrice>, IVariantTierPriceRepositoryQuery
{
    public VariantTierPriceRepositoryQuery(ApplicationDbContext context)
        : base(context)
    {
    }
}
