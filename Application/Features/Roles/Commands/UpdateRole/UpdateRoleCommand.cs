using MediatR;

namespace Application.Features.Roles.Commands.UpdateRole;

public sealed class UpdateRoleCommand : IRequest
{
    public Guid Id { get; set; }
    public string? Description { get; set; }
    public List<string> Permissions { get; set; } = new();
}
