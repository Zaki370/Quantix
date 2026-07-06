using Domain.Entities.Classification;

namespace Application.Common.Interfaces.Repositories;

public interface IShippingClassRepositoryQuery : IGenericRepositoryQuery<ShippingClass>
{
    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);
}