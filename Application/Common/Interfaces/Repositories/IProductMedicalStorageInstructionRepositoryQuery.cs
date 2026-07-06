using Domain.Entities.Medical;

namespace Application.Common.Interfaces.Repositories;

public interface IProductMedicalStorageInstructionRepositoryQuery : IGenericRepositoryQuery<ProductMedicalStorageInstruction>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
