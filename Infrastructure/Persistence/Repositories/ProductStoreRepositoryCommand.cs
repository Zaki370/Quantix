using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class ProductStoreRepositoryCommand
    : GenericRepositoryCommand<ProductStore>, IProductStoreRepositoryCommand
{
    public ProductStoreRepositoryCommand(ApplicationDbContext context)
        : base(context)
    {
    }
}
