using Domain.Entities.Medical;

namespace Application.Common.Interfaces.Repositories;

public interface IProductMedicalDosageInstructionRepositoryQuery : IGenericRepositoryQuery<ProductMedicalDosageInstruction>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
