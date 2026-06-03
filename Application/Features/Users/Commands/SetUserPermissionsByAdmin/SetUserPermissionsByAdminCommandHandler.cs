using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.Users.Commands.SetUserPermissionsByAdmin;

public class SetUserPermissionsByAdminCommandHandler : IRequestHandler<SetUserPermissionsByAdminCommand>
{
    private readonly IUserRepositoryQuery _userQuery;
    private readonly IUserPermissionRepositoryCommand _userPermissionCommand;
    private readonly IUnitOfWork _uow;

    public SetUserPermissionsByAdminCommandHandler(
        IUserRepositoryQuery userQuery,
        IUserPermissionRepositoryCommand userPermissionCommand,
        IUnitOfWork uow)
    {
        _userQuery = userQuery;
        _userPermissionCommand = userPermissionCommand;
        _uow = uow;
    }

    public async Task Handle(SetUserPermissionsByAdminCommand request, CancellationToken cancellationToken)
    {
        var user = await _userQuery.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.USER_NOT_FOUND);

        var permissions = new List<Permission>();
        foreach (var permName in request.Permissions.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (!Enum.TryParse<Permission>(permName, ignoreCase: true, out var permission))
                throw new ValidationException(ErrorCode.PERMISSION_INVALID, $"Unknown permission: '{permName}'.");

            permissions.Add(permission);
        }

        await _userPermissionCommand.ReplaceUserPermissionsAsync(request.Id, permissions, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
    }
}
