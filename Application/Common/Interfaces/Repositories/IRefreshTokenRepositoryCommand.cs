using Domain.Entities.Identity;

namespace Application.Common.Interfaces.Repositories;

public interface IRefreshTokenRepositoryCommand : IGenericRepositoryCommand<RefreshToken>
{
    /// <summary>
    /// Widerruft alle RefreshTokens eines Benutzers
    /// </summary>
    Task RevokeAllTokensAsync(Guid userId, string revokedByIp, CancellationToken cancellationToken = default);

    /// <summary>
    /// Widerruft einen bestimmten Token
    /// </summary>
    Task RevokeTokenAsync(string token, string revokedByIp, CancellationToken cancellationToken = default);

    /// <summary>
    /// Löscht abgelaufene Tokens
    /// </summary>
    Task DeleteExpiredTokensAsync(CancellationToken cancellationToken = default);
}