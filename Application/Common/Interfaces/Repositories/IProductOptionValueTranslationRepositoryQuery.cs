using Domain.Entities.Catalog;

namespace Application.Common.Interfaces.Repositories;

public interface IProductOptionValueTranslationRepositoryQuery : IGenericRepositoryQuery<ProductOptionValueTranslation>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
