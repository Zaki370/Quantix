using Application.Dtos;
using AutoMapper;
using Domain.Entities.Identity;

namespace Application.Common.Mappings;

public sealed class RefreshTokenProfile : Profile
{
    public RefreshTokenProfile()
    {
        // RefreshToken → RefreshTokenResponseDto
        CreateMap<RefreshToken, RefreshTokenResponseDto>()
            .ForMember(dest => dest.RefreshToken, opt => opt.MapFrom(src => src.Token))
            .ForMember(dest => dest.ExpiresIn, opt => opt.MapFrom(_ => 900))
            // AccessToken kommt NICHT aus RefreshToken → muss extern gesetzt werden
            .ForMember(dest => dest.AccessToken, opt => opt.Ignore());
    }
}
