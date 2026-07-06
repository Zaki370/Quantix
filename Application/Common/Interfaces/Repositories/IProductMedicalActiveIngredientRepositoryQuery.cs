using Domain.Entities.Medical;

namespace Application.Common.Interfaces.Repositories;

public interface IProductMedicalActiveIngredientRepositoryQuery : IGenericRepositoryQuery<ProductMedicalActiveIngredient>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
