namespace Application.Common.Interfaces;

public interface IPermissionProvider
{
    Task<IReadOnlyList<string>> GetPermissionsForUserAsync(Guid userId, CancellationToken cancellationToken = default);
}
