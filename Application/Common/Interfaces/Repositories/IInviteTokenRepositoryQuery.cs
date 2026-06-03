using Domain.Entities;

namespace Application.Common.Interfaces.Repositories;

public interface IInviteTokenRepositoryQuery : IGenericRepositoryQuery<InviteToken>
{
    /// <summary>
    /// Holt gültigen Invite Token (nicht verwendet, nicht abgelaufen)
    /// </summary>
    Task<InviteToken?> GetValidTokenAsync(string token, CancellationToken cancellationToken = default);

    /// <summary>
    /// Prüft ob bereits ein gültiger Invite für diese Email existiert
    /// </summary>
    Task<bool> HasValidInviteAsync(string email, CancellationToken cancellationToken = default);
}