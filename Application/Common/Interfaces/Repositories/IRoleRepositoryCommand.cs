using Domain.Entities.Identity;
using Domain.Enums;

namespace Application.Common.Interfaces.Repositories;

public interface IRoleRepositoryCommand
{
    Task AddAsync(Role role, CancellationToken cancellationToken = default);
    void Update(Role role);
    void Delete(Role role);
    Task SetPermissionsAsync(Guid roleId, IEnumerable<Permission> permissions, CancellationToken cancellationToken = default);
}
