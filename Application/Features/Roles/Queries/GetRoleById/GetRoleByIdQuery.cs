using Application.Features.Roles.Dtos;
using MediatR;

namespace Application.Features.Roles.Queries.GetRoleById;

public sealed record GetRoleByIdQuery(Guid Id) : IRequest<RoleDto?>;
