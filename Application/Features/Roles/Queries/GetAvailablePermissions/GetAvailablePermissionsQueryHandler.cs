using Application.Features.Roles.Dtos;
using MediatR;

namespace Application.Features.Roles.Queries.GetAvailablePermissions;

public class GetAvailablePermissionsQueryHandler : IRequestHandler<GetAvailablePermissionsQuery, List<PermissionGroupDto>>
{
    public Task<List<PermissionGroupDto>> Handle(GetAvailablePermissionsQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(PermissionCategories.All);
    }
}
