using Domain.Entities.Classification;

namespace Application.Common.Interfaces.Repositories;

public interface ITaxClassRepositoryQuery : IGenericRepositoryQuery<TaxClass>
{
    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<TaxClass?> GetDefaultAsync(CancellationToken cancellationToken = default);
}