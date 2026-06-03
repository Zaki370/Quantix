using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.Roles.Commands.SetRolePermissions;

public class SetRolePermissionsCommandHandler : IRequestHandler<SetRolePermissionsCommand>
{
    private readonly IRoleRepositoryQuery _roleQuery;
    private readonly IRoleRepositoryCommand _roleCommand;
    private readonly IUnitOfWork _uow;

    public SetRolePermissionsCommandHandler(
        IRoleRepositoryQuery roleQuery,
        IRoleRepositoryCommand roleCommand,
        IUnitOfWork uow)
    {
        _roleQuery = roleQuery;
        _roleCommand = roleCommand;
        _uow = uow;
    }

    public async Task Handle(SetRolePermissionsCommand request, CancellationToken cancellationToken)
    {
        var exists = await _roleQuery.GetByIdWithPermissionsAsync(request.RoleId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.ROLE_NOT_FOUND);

        var permissions = request.Permissions
            .Select(p => Enum.TryParse<Permission>(p, out var result) ? (Permission?)result : null)
            .Where(p => p.HasValue)
            .Select(p => p!.Value);

        await _roleCommand.SetPermissionsAsync(request.RoleId, permissions, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
    }
}
