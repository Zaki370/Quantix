using Domain.Entities.Catalog;

namespace Application.Common.Interfaces.Repositories;

/// <summary>
/// Query repository für ProductVariant (Lesen)
/// </summary>
public interface IProductVariantRepositoryQuery : IGenericRepositoryQuery<ProductVariant>
{
    Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> SkuExistsAsync(string sku, CancellationToken cancellationToken = default);
}