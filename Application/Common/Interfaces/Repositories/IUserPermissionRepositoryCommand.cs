using Domain.Enums;

namespace Application.Common.Interfaces.Repositories;

public interface IUserPermissionRepositoryCommand
{
    Task ReplaceUserPermissionsAsync(Guid userId, IEnumerable<Permission> permissions, CancellationToken cancellationToken = default);
}
