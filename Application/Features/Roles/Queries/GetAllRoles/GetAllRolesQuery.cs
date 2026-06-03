using Application.Features.Roles.Dtos;
using MediatR;

namespace Application.Features.Roles.Queries.GetAllRoles;

public sealed record GetAllRolesQuery : IRequest<List<RoleDto>>;
