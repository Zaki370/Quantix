using Domain.Entities.Medical;

namespace Application.Common.Interfaces.Repositories;

public interface IProductMedicalApprovalRepositoryQuery : IGenericRepositoryQuery<ProductMedicalApproval>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
