using Application.Common.Models;
using Domain.Entities.Identity;

namespace Application.Common.Interfaces.Repositories;

public interface IUserRepositoryQuery : IGenericRepositoryQuery<User>
{
    /// <summary>
    /// Holt Benutzer anhand der Email
    /// </summary>
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Holt Benutzer inklusive RefreshTokens
    /// </summary>
    Task<User?> GetByIdWithTokensAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Prüft ob Email bereits existiert
    /// </summary>
    Task<bool> IsEmailUniqueAsync(string email, Guid? excludeUserId = null, CancellationToken cancellationToken = default);
    
    // <summary>
    /// Prüft ob Admin bereits existiert
    /// </summary>
    Task<bool> HasAnyAdminAsync(CancellationToken cancellationToken = default);

    // <summary>
    /// Prüft ob echtes Admin (kein seed) bereits existiert
    /// </summary>
    Task<bool> ExistsRealAdminWithMfaAsync(CancellationToken cancellationToken = default);

}