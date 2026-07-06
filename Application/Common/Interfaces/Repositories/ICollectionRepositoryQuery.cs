using Domain.Entities.Catalog;

namespace Application.Common.Interfaces.Repositories;

public interface ICollectionRepositoryQuery : ITranslationRepositoryQuery<Collection, CollectionTranslation>
{
    Task<bool> ExistsBySlugAsync(string slug, CancellationToken cancellationToken = default);
}