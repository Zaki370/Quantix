using Domain.Entities.Safety;

namespace Application.Common.Interfaces.Repositories;

public interface IProductSafetyTranslationRepositoryQuery : IGenericRepositoryQuery<ProductSafetyTranslation>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
