using Domain.Entities;
using Domain.Enums;

namespace Application.Common.Interfaces.Repositories;

public interface IBrandRepositoryQuery : IGenericRepositoryQuery<Brand>
{
    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(string name, Language language, CancellationToken cancellationToken = default, Guid? excludeBrandId = null);
}