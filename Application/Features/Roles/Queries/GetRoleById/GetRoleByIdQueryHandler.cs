using Application.Common.Interfaces.Repositories;
using Application.Features.Roles.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.Roles.Queries.GetRoleById;

public class GetRoleByIdQueryHandler : IRequestHandler<GetRoleByIdQuery, RoleDto?>
{
    private readonly IRoleRepositoryQuery _roleQuery;
    private readonly IMapper _mapper;

    public GetRoleByIdQueryHandler(IRoleRepositoryQuery roleQuery, IMapper mapper)
    {
        _roleQuery = roleQuery;
        _mapper = mapper;
    }

    public async Task<RoleDto?> Handle(GetRoleByIdQuery request, CancellationToken cancellationToken)
    {
        var role = await _roleQuery.GetByIdWithPermissionsAsync(request.Id, cancellationToken);
        return role is null ? null : _mapper.Map<RoleDto>(role);
    }
}
