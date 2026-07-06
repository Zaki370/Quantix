using Domain.Entities.Medical;

namespace Application.Common.Interfaces.Repositories;

public interface IProductMedicalInteractionRepositoryQuery : IGenericRepositoryQuery<ProductMedicalInteraction>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
