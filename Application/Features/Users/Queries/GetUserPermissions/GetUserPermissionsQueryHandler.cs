using Application.Common.Exceptions;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.Users.Queries.GetUserPermissions;

public class GetUserPermissionsQueryHandler : IRequestHandler<GetUserPermissionsQuery, List<string>>
{
    private readonly IUserRepositoryQuery _userQuery;
    private readonly IUserPermissionRepositoryQuery _userPermissionQuery;

    public GetUserPermissionsQueryHandler(
        IUserRepositoryQuery userQuery,
        IUserPermissionRepositoryQuery userPermissionQuery)
    {
        _userQuery = userQuery;
        _userPermissionQuery = userPermissionQuery;
    }

    public async Task<List<string>> Handle(GetUserPermissionsQuery request, CancellationToken cancellationToken)
    {
        var user = await _userQuery.GetByIdAsync(request.UserId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.USER_NOT_FOUND);

        return await _userPermissionQuery.GetPermissionsByUserIdAsync(request.UserId, cancellationToken);
    }
}
