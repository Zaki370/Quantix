using MediatR;

namespace Application.Features.Roles.Commands.SetRolePermissions;

public sealed class SetRolePermissionsCommand : IRequest
{
    public Guid RoleId { get; set; }
    public List<string> Permissions { get; set; } = new();
}
