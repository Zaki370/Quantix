using Application.Features.Size.Commands.CreateSize;
using Application.Features.Size.Commands.UpdateSize;
using Application.Features.Size.Dtos;
using AutoMapper;
using Domain.Entities.Classification;
using Domain.Enums;

namespace Application.Common.Mappings;

public class SizeProfile : Profile
{
    public SizeProfile()
    {
        //
        // Size → SizeResponseDto (mit Fallback)
        //
        CreateMap<Size, SizeResponseDto>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom((src, dest, _, ctx) =>
            {
                var lang = (Language)ctx.Items["lang"];

                var translation = src.Translations
                    .FirstOrDefault(t => t.Language == lang)
                    ?? src.Translations.First();

                return translation.Name;
            }))
            .ForMember(dest => dest.DisplayName, opt => opt.MapFrom((src, dest, _, ctx) =>
            {
                var lang = (Language)ctx.Items["lang"];

                var translation = src.Translations
                    .FirstOrDefault(t => t.Language == lang)
                    ?? src.Translations.First();

                return translation.DisplayName;
            }))
            .ForMember(dest => dest.Description, opt => opt.MapFrom((src, dest, _, ctx) =>
            {
                var lang = (Language)ctx.Items["lang"];

                var translation = src.Translations
                    .FirstOrDefault(t => t.Language == lang)
                    ?? src.Translations.First();

                return translation.Description;
            }));


        //
        // CreateSizeCommand → Size
        //
        CreateMap<CreateSizeCommand, Size>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.ProductVariants, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());


        //
        // CreateSizeCommand → SizeTranslation
        //
        CreateMap<CreateSizeCommand, SizeTranslation>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.SizeId, opt => opt.Ignore())
            .ForMember(dest => dest.Size, opt => opt.Ignore())
            .ForMember(dest => dest.Language, opt => opt.MapFrom(src => src.Language));


        //
        // UpdateSizeCommand → Size
        //
        CreateMap<UpdateSizeCommand, Size>()
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.ProductVariants, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());


        //
        // UpdateSizeCommand → SizeTranslation
        //
        CreateMap<UpdateSizeCommand, SizeTranslation>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.SizeId, opt => opt.Ignore())
            .ForMember(dest => dest.Size, opt => opt.Ignore())
            .ForMember(dest => dest.Language, opt => opt.MapFrom(src => src.Language));
    }
}
