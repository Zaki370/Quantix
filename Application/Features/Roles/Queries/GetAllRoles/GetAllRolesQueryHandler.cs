using Application.Common.Interfaces.Repositories;
using Application.Features.Roles.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.Roles.Queries.GetAllRoles;

public class GetAllRolesQueryHandler : IRequestHandler<GetAllRolesQuery, List<RoleDto>>
{
    private readonly IRoleRepositoryQuery _roleQuery;
    private readonly IMapper _mapper;

    public GetAllRolesQueryHandler(IRoleRepositoryQuery roleQuery, IMapper mapper)
    {
        _roleQuery = roleQuery;
        _mapper = mapper;
    }

    public async Task<List<RoleDto>> Handle(GetAllRolesQuery request, CancellationToken cancellationToken)
    {
        var roles = await _roleQuery.GetAllWithPermissionsAsync(cancellationToken);
        return _mapper.Map<List<RoleDto>>(roles);
    }
}
