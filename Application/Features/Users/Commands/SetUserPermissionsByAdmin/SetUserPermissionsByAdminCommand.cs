using Domain.Enums;
using MediatR;

namespace Application.Features.Users.Commands.SetUserPermissionsByAdmin;

public sealed class SetUserPermissionsByAdminCommand : IRequest
{
    public Guid Id { get; set; }

    /// <summary>
    /// Die Permissions, die dem User direkt zugewiesen werden sollen (Replace-Semantik).
    /// Alle bisherigen direkten Permissions werden ersetzt.
    /// </summary>
    public List<string> Permissions { get; set; } = new();
}
