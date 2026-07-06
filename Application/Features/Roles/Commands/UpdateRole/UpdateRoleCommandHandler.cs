using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Domain.Entities.Identity;
using Domain.Enums;
using MediatR;

namespace Application.Features.Roles.Commands.UpdateRole;

public class UpdateRoleCommandHandler : IRequestHandler<UpdateRoleCommand>
{
    private readonly IRoleRepositoryQuery _roleQuery;
    private readonly IRoleRepositoryCommand _roleCommand;
    private readonly IUnitOfWork _uow;

    public UpdateRoleCommandHandler(
        IRoleRepositoryQuery roleQuery,
        IRoleRepositoryCommand roleCommand,
        IUnitOfWork uow)
    {
        _roleQuery = roleQuery;
        _roleCommand = roleCommand;
        _uow = uow;
    }

    public async Task Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await _roleQuery.GetByIdWithPermissionsAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.ROLE_NOT_FOUND);

        var permissions = request.Permissions
            .Select(p => Enum.TryParse<Permission>(p, out var result) ? (Permission?)result : null)
            .Where(p => p.HasValue)
            .Select(p => p!.Value);

        await _roleCommand.SetPermissionsAsync(request.Id, permissions, cancellationToken);

        var tracked = new Role
        {
            Id = role.Id,
            Name = role.Name,
            IsSystem = role.IsSystem,
            Description = request.Description
        };

        _roleCommand.Update(tracked);
        await _uow.SaveChangesAsync(cancellationToken);
    }
}
