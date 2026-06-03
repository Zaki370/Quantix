using Domain.Entities;

namespace Application.Common.Interfaces.Repositories;

public interface ICollectionRepositoryQuery : IGenericRepositoryQuery<Collection>
{
    Task<bool> ExistsBySlugAsync(string slug, CancellationToken cancellationToken = default);
}