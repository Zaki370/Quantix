using Domain.Entities.Identity;
using Domain.Enums;

namespace Application.Common.Interfaces.Repositories;

public interface IUserRepositoryCommand : IGenericRepositoryCommand<User>
{
    /// <summary>
    /// Aktualisiert LastLoginAt
    /// </summary>
    Task UpdateLastLoginAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Aktualisiert MFA Secret
    /// </summary>
    Task UpdateMfaSecretAsync(Guid userId, string? secretKey, MfaMethod method, CancellationToken cancellationToken = default);

    /// <summary>
    /// Aktiviert MFA
    /// </summary>
    Task EnableMfaAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deaktiviert MFA
    /// </summary>
    Task DisableMfaAsync(Guid userId, CancellationToken cancellationToken = default);
}