using Domain.Enums;

namespace Api.Security.Requirements;

public class PermissionRequirement : IPermissionRequirement
{
    public PermissionRequirement(Permission permission)
    {
        Permission = permission;
    }

    public Permission Permission { get; }
}
