using Application.Features.Roles.Dtos;
using MediatR;

namespace Application.Features.Roles.Queries.GetAvailablePermissions;

public sealed record GetAvailablePermissionsQuery : IRequest<List<PermissionGroupDto>>;
