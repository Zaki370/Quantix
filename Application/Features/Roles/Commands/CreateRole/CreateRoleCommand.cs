using Application.Features.Roles.Dtos;
using MediatR;

namespace Application.Features.Roles.Commands.CreateRole;

public sealed class CreateRoleCommand : IRequest<RoleDto>
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public List<string> Permissions { get; set; } = new();
}
