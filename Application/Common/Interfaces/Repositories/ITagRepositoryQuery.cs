using Domain.Entities.Catalog;

namespace Application.Common.Interfaces.Repositories;

public interface ITagRepositoryQuery : IGenericRepositoryQuery<Tag>
{
    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);
}