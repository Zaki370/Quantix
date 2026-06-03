using Domain.Entities;

namespace Application.Common.Interfaces.Repositories;

public interface IVariantImageRepositoryQuery : IGenericRepositoryQuery<VariantImage>
{
    Task<IReadOnlyList<VariantImage>> GetByVariantIdAsync(Guid variantId, CancellationToken ct);
    Task<bool> ProductVariantExistsAsync(Guid variantId, CancellationToken ct);
}
