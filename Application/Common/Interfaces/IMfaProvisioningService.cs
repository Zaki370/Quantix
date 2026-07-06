using Domain.Entities.Identity;

namespace Application.Common.Interfaces;

public interface IMfaProvisioningService
{
    /// <summary>
    /// Creates recovery codes only if none exist yet (first-time MFA enable or seed-admin bootstrap).
    /// Returns the plain-text codes, or an empty list when codes already existed.
    /// </summary>
    Task<List<string>> EnsureRecoveryCodesAsync(User user, CancellationToken ct);

    /// <summary>
    /// Always deletes existing recovery codes and generates a fresh set.
    /// Must be called on every MFA method change (Case 2) and after every enrollment persist.
    /// </summary>
    Task<List<string>> RegenerateRecoveryCodesAsync(User user, CancellationToken ct);
}
