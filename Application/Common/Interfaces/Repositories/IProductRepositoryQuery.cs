using Domain.Entities.Catalog;

namespace Application.Common.Interfaces.Repositories;

/// <summary>
/// Query repository für Product (Lesen)
/// </summary>
public interface IProductRepositoryQuery : IGenericRepositoryQuery<Product>
{
    Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken = default);
    Task<Product?> GetProductWithAllDataAsync(Guid id, CancellationToken cancellationToken);
    Task<List<Product>> GetProductListAsync(CancellationToken cancellationToken);
    Task<bool> ProductExistsAsync(string name, Guid storeId);
    Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellationToken = default);
}