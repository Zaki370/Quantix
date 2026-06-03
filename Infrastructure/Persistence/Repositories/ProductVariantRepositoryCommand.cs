using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class ProductVariantRepositoryCommand
    : GenericRepositoryCommand<ProductVariant>, IProductVariantRepositoryCommand
{
    public ProductVariantRepositoryCommand(ApplicationDbContext context)
        : base(context)
    {
    }
}
