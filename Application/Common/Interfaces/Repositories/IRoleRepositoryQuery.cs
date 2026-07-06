using Domain.Entities.Identity;

namespace Application.Common.Interfaces.Repositories;

public interface IRoleRepositoryQuery
{
    Task<List<Role>> GetAllWithPermissionsAsync(CancellationToken cancellationToken = default);
    Task<Role?> GetByIdWithPermissionsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Role?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<List<string>> GetPermissionsByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
}
