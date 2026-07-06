using Domain.Entities.Medical;

namespace Application.Common.Interfaces.Repositories;

public interface IProductMedicalDosageFormRepositoryQuery : IGenericRepositoryQuery<ProductMedicalDosageForm>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
