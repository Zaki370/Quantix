using Application.Features.Users.Commands.CreateUserByAdmin;
using Application.Features.Users.Dtos;
using AutoMapper;
using Domain.Entities.Identity;

namespace Application.Common.Mappings;

public sealed class UserProfile : Profile
{
    public UserProfile()
    {        
        // User → UserDto
        CreateMap<User, UserDto>()
            .ForMember(dest => dest.Role,
                opt => opt.MapFrom(src => src.Role.ToString()))
            .ForMember(dest => dest.CanDisableMfa,
                opt => opt.MapFrom(src => src.Role != Domain.Enums.UserRole.Admin));

        // User → CurrentUserDto
        CreateMap<User, CurrentUserDto>()
            .ForMember(dest => dest.Role,
                opt => opt.MapFrom(src => src.Role.ToString()))
            .ForMember(dest => dest.MfaMethod,
                opt => opt.MapFrom(src =>
                    src.IsMfaEnabled
                        ? src.MfaMethod.ToString()
                        : null))
            .ForMember(dest => dest.CanDisableMfa,
                opt => opt.MapFrom(src => src.Role != Domain.Enums.UserRole.Admin));

        // RegisterCommand → User
        //CreateMap<RegisterCommand, User>()
        //    .ForMember(dest => dest.Id,
        //        opt => opt.MapFrom(_ => Guid.NewGuid()))
        //    .ForMember(dest => dest.Role,
        //        opt => opt.MapFrom(_ => Domain.Enums.UserRole.User))
        //    .ForMember(dest => dest.IsActive,
        //        opt => opt.MapFrom(_ => true))
        //    .ForMember(dest => dest.IsEmailConfirmed,
        //        opt => opt.MapFrom(_ => false))
        //    .ForMember(dest => dest.CreatedAt,
        //        opt => opt.MapFrom(_ => DateTime.UtcNow));

        // User → UserResponseDto
        CreateMap<User, UserResponseDto>()
            .ForMember(dest => dest.Role,
                opt => opt.MapFrom(src => src.Role.ToString()));

        // CreateUserCommand → User
        CreateMap<CreateUserByAdminCommand, User>()
            .ForMember(dest => dest.Id,
                opt => opt.MapFrom(_ => Guid.NewGuid()))
            .ForMember(dest => dest.IsEmailConfirmed,
                opt => opt.MapFrom(_ => false))
            .ForMember(dest => dest.CreatedAt,
                opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ForMember(dest => dest.PasswordHash,
                opt => opt.Ignore());            
    }
}
