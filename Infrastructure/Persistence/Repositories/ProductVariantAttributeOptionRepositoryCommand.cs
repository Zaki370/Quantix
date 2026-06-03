using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class ProductVariantAttributeOptionRepositoryCommand : GenericRepositoryCommand<ProductVariantAttributeOption>, IProductVariantAttributeOptionRepositoryCommand
{
    public ProductVariantAttributeOptionRepositoryCommand(ApplicationDbContext context)
        : base(context)
    {
    }
}
