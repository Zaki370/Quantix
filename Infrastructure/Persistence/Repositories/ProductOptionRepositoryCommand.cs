using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class ProductOptionRepositoryCommand
    : GenericRepositoryCommand<ProductOption>, IProductOptionRepositoryCommand
{
    public ProductOptionRepositoryCommand(ApplicationDbContext context)
        : base(context)
    {
    }
}
