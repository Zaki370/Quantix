using Domain.Entities.Identity;

namespace Application.Common.Interfaces.Repositories;

public interface IRefreshTokenRepositoryQuery : IGenericRepositoryQuery<RefreshToken>
{
    /// <summary>
    /// Holt RefreshToken anhand des Tokens
    /// </summary>
    Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken cancellationToken = default);

    /// <summary>
    /// Holt alle aktiven RefreshTokens eines Benutzers
    /// </summary>
    Task<IReadOnlyList<RefreshToken>> GetActiveTokensByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Holt abgelaufene RefreshTokens
    /// </summary>
    Task<IReadOnlyList<RefreshToken>> GetExpiredTokensAsync(CancellationToken cancellationToken = default);
}