using Application.Common.Interfaces.Repositories;
using Domain.Entities.Catalog.Attributes;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class ProductVariantAttributeOptionRepositoryQuery : GenericRepositoryQuery<ProductVariantAttributeOption>, IProductVariantAttributeOptionRepositoryQuery
{
    public ProductVariantAttributeOptionRepositoryQuery(ApplicationDbContext context) : base(context)
    {
    }
}