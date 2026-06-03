using Domain.Entities;

namespace Application.Common.Interfaces.Repositories;

public interface IInviteTokenRepositoryCommand : IGenericRepositoryCommand<InviteToken>
{
    /// <summary>
    /// Markiert Token als verwendet
    /// </summary>
    Task MarkAsUsedAsync(string token, CancellationToken cancellationToken = default);

    /// <summary>
    /// Löscht alle abgelaufenen Invite Tokens
    /// </summary>
    Task DeleteExpiredTokensAsync(CancellationToken cancellationToken = default);

    Task<InviteToken?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
}