using Domain.Entities;

namespace Application.Common.Interfaces.Repositories;

/// <summary>
/// Query repository für Product (Lesen)
/// </summary>
public interface IProductRepositoryQuery : IGenericRepositoryQuery<Product>
{
    Task<bool> SlugExistsAsync(string slug, Guid storeId, CancellationToken cancellationToken = default);
    Task<Product?> GetProductWithAllDataAsync(Guid id, CancellationToken cancellationToken);
    Task<List<Product>> GetProductListAsync(CancellationToken cancellationToken);
    Task<bool> ProductExistsAsync(string name, Guid storeId);

}