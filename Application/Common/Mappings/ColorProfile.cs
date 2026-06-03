using Application.Features.Color.Commands.CreateColor;
using Application.Features.Color.Commands.UpdateColor;
using Application.Features.Color.Dtos;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;

namespace Application.Common.Mappings;

public class ColorProfile : Profile
{
    public ColorProfile()
    {
        //
        // Color → ColorResponseDto (mit Fallback)
        //
        CreateMap<Color, ColorResponseDto>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom((src, dest, _, ctx) =>
            {
                var lang = (Language)ctx.Items["lang"];

                var translation = src.Translations
                    .FirstOrDefault(t => t.Language == lang)
                    ?? src.Translations.First();

                return translation.Name;
            }));


        //
        // CreateColorCommand → Color
        //
        CreateMap<CreateColorCommand, Color>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.ProductVariants, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());


        //
        // CreateColorCommand → ColorTranslation
        //
        CreateMap<CreateColorCommand, ColorTranslation>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.ColorId, opt => opt.Ignore())
            .ForMember(dest => dest.Color, opt => opt.Ignore())
            .ForMember(dest => dest.Language, opt => opt.MapFrom(src => src.Language));


        //
        // UpdateColorCommand → Color
        //
        CreateMap<UpdateColorCommand, Color>()
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.ProductVariants, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());


        //
        // UpdateColorCommand → ColorTranslation
        //
        CreateMap<UpdateColorCommand, ColorTranslation>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.ColorId, opt => opt.Ignore())
            .ForMember(dest => dest.Color, opt => opt.Ignore())
            .ForMember(dest => dest.Language, opt => opt.MapFrom(src => src.Language));
    }
}
