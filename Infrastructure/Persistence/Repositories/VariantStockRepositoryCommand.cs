using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class VariantStockRepositoryCommand
    : GenericRepositoryCommand<VariantStock>, IVariantStockRepositoryCommand
{
    public VariantStockRepositoryCommand(ApplicationDbContext context)
        : base(context)
    {
    }
}
