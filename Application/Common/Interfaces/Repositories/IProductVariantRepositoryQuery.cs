using Domain.Entities;

namespace Application.Common.Interfaces.Repositories;

/// <summary>
/// Query repository für ProductVariant (Lesen)
/// </summary>
public interface IProductVariantRepositoryQuery : IGenericRepositoryQuery<ProductVariant>
{
    Task<bool> SkuExistsAsync(string sku, CancellationToken cancellationToken = default);
}