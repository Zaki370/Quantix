using Domain.Entities.Catalog;

namespace Application.Common.Interfaces.Repositories;

public interface IProductVariantImageRepositoryQuery : IGenericRepositoryQuery<ProductVariantImage>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
