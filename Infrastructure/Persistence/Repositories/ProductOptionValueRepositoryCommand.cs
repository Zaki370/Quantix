using Application.Common.Interfaces.Repositories;
using Domain.Entities.Catalog;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class ProductOptionValueRepositoryCommand
    : GenericRepositoryCommand<ProductOptionValue>, IProductOptionValueRepositoryCommand
{
    public ProductOptionValueRepositoryCommand(ApplicationDbContext context)
        : base(context)
    {
    }
}
