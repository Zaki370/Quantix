using Domain.Entities.Identity;

namespace Application.Common.Interfaces.Repositories;

public interface IUserRoleAssignmentRepositoryCommand : IGenericRepositoryCommand<User>
{
    Task AssignRoleAsync(Guid userId, string roleName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Ersetzt alle Rollenzuweisungen eines Users durch die angegebenen Rollen (Replace-Semantik).
    /// </summary>
    Task ReplaceUserRolesAsync(Guid userId, IEnumerable<Guid> roleIds, CancellationToken cancellationToken = default);
}
