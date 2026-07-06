using Domain.Entities.Catalog;

namespace Application.Common.Interfaces.Repositories;

public interface IVariantImageRepositoryQuery : IGenericRepositoryQuery<ProductVariantImage>
{
    Task<IReadOnlyList<ProductVariantImage>> GetByVariantIdAsync(Guid variantId, CancellationToken ct);
    Task<bool> ProductVariantExistsAsync(Guid variantId, CancellationToken ct);
}
