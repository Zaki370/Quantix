using Application.Features.Roles.Dtos;
using AutoMapper;
using Domain.Entities.Identity;

namespace Application.Common.Mappings;

public class RoleProfile : Profile
{
    public RoleProfile()
    {
        CreateMap<Role, RoleDto>()
            .ForMember(dest => dest.Permissions, opt => opt.MapFrom(src => src.RolePermissions
                .Select(rp => rp.Permission.ToString())
                .OrderBy(p => p)
                .ToList()
            ));
    }
}
