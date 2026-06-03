using Domain.Entities;

namespace Application.Common.Interfaces.Repositories;

public interface ICategoryRepositoryQuery : IGenericRepositoryQuery<Category>
{
    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);
}
