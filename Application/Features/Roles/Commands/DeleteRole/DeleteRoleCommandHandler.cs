using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Domain.Entities.Identity;
using Domain.Enums;
using MediatR;

namespace Application.Features.Roles.Commands.DeleteRole;

public class DeleteRoleCommandHandler : IRequestHandler<DeleteRoleCommand>
{
    private readonly IRoleRepositoryQuery _roleQuery;
    private readonly IRoleRepositoryCommand _roleCommand;
    private readonly IUnitOfWork _uow;

    public DeleteRoleCommandHandler(
        IRoleRepositoryQuery roleQuery,
        IRoleRepositoryCommand roleCommand,
        IUnitOfWork uow)
    {
        _roleQuery = roleQuery;
        _roleCommand = roleCommand;
        _uow = uow;
    }

    public async Task Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await _roleQuery.GetByIdWithPermissionsAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.ROLE_NOT_FOUND);

        if (role.IsSystem)
            throw new ValidationException(ErrorCode.ROLE_SYSTEM_DELETE_FORBIDDEN);

        _roleCommand.Delete(new Role { Id = role.Id, Name = role.Name, IsSystem = role.IsSystem });
        await _uow.SaveChangesAsync(cancellationToken);
    }
}
