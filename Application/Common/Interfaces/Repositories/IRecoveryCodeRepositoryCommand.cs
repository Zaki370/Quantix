using Domain.Entities.Identity;

namespace Application.Common.Interfaces.Repositories;

public interface IRecoveryCodeRepositoryCommand : IGenericRepositoryCommand<RecoveryCode>
{
    /// <summary>
    /// Deletes all recovery codes for a user so they can be regenerated.
    /// </summary>
    Task DeleteByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
}