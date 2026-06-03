using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class ProductAttributeDefinitionRepositoryQuery
    : GenericRepositoryQuery<ProductVariantAttributeDefinition>, IProductVariantAttributeDefinitionRepositoryQuery
{
    public ProductAttributeDefinitionRepositoryQuery(ApplicationDbContext context)
        : base(context)
    {
    }
}