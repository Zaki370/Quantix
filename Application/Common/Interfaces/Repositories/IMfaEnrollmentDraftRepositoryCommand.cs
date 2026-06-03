using Domain.Entities.Identity;

namespace Application.Common.Interfaces.Repositories;

public interface IMfaEnrollmentDraftRepositoryCommand : IGenericRepositoryCommand<MfaEnrollmentDraft>
{
    /// <summary>
    /// Deletes all drafts for a given email (used for Case 1 – new user bootstrap).
    /// </summary>
    Task DeleteByEmailAsync(string email);

    /// <summary>
    /// Deletes all drafts linked to an existing user (used for Cases 2 &amp; 3 – method switch / first-time enable).
    /// </summary>
    Task DeleteByUserIdAsync(Guid userId);
}
