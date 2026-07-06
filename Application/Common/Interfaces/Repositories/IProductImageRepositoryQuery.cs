using Domain.Entities.Catalog;

namespace Application.Common.Interfaces.Repositories;

/// <summary>
/// Query repository für ProductImage (Lesen)
/// </summary>
public interface IProductImageRepositoryQuery
{
    /// <summary>
    /// Holt alle Bilder eines Products
    /// </summary>
    Task<IReadOnlyList<ProductImage>> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Holt das Hauptbild eines Products
    /// </summary>
    Task<ProductImage?> GetMainImageByProductIdAsync(Guid productId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Holt Bild anhand ID
    /// </summary>
    Task<ProductImage?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}