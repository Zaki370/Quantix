using Domain.Entities.Identity;

namespace Application.Common.Interfaces.Repositories;

public interface IRecoveryCodeRepositoryQuery : IGenericRepositoryQuery<RecoveryCode>
{
    Task<bool> HasRecoveryCodesAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<List<RecoveryCode>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
}
