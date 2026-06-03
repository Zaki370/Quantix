using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;

namespace Infrastructure.Services;

public class PermissionProvider : IPermissionProvider
{
    private readonly IRoleRepositoryQuery _roleRepository;

    public PermissionProvider(IRoleRepositoryQuery roleRepository)
    {
        _roleRepository = roleRepository;
    }

    public async Task<IReadOnlyList<string>> GetPermissionsForUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var permissions = await _roleRepository.GetPermissionsByUserIdAsync(userId, cancellationToken);
        return permissions.AsReadOnly();
    }
}
