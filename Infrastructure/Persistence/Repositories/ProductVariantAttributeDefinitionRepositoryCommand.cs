using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class ProductVariantAttributeDefinitionRepositoryCommand : GenericRepositoryCommand<ProductVariantAttributeDefinition>, IProductVariantAttributeDefinitionRepositoryCommand
{
    public ProductVariantAttributeDefinitionRepositoryCommand(ApplicationDbContext context)
        : base(context)
    {
    }
}