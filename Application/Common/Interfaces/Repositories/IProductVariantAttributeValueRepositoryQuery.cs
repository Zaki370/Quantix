using Domain.Entities.Catalog.Attributes;

namespace Application.Common.Interfaces.Repositories;

public interface IProductVariantAttributeValueRepositoryQuery : IGenericRepositoryQuery<ProductVariantAttributeValue>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
