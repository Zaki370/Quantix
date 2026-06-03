using Domain.Enums;

namespace Api.Security.Requirements;

public interface IPermissionRequirement
{
    Permission Permission { get; }
}
