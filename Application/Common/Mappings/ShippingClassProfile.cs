using Application.Features.ShippingClass.Commands.CreateShippingClass;
using Application.Features.ShippingClass.Commands.UpdateShippingClass;
using Application.Features.ShippingClass.Dtos;
using AutoMapper;
using Domain.Entities.Classification;
using Domain.Enums;

namespace Application.Common.Mappings;

public class ShippingClassProfile : Profile
{
    public ShippingClassProfile()
    {
        //
        // ShippingClass → ShippingClassResponseDto (mit Fallback)
        //
        CreateMap<ShippingClass, ShippingClassResponseDto>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom((src, dest, _, ctx) =>
            {
                var lang = (Language)ctx.Items["lang"];

                var translation = src.Translations
                    .FirstOrDefault(t => t.Language == lang)
                    ?? src.Translations.First();

                return translation.Name;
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
        // CreateShippingClassCommand → ShippingClass
        //
        CreateMap<CreateShippingClassCommand, ShippingClass>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.ProductVariants, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());


        //
        // CreateShippingClassCommand → ShippingClassTranslation
        //
        CreateMap<CreateShippingClassCommand, ShippingClassTranslation>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.ShippingClassId, opt => opt.Ignore())
            .ForMember(dest => dest.ShippingClass, opt => opt.Ignore())
            .ForMember(dest => dest.Language, opt => opt.MapFrom(src => src.Language));


        //
        // UpdateShippingClassCommand → ShippingClass
        //
        CreateMap<UpdateShippingClassCommand, ShippingClass>()
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.ProductVariants, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());


        //
        // UpdateShippingClassCommand → ShippingClassTranslation
        //
        CreateMap<UpdateShippingClassCommand, ShippingClassTranslation>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.ShippingClassId, opt => opt.Ignore())
            .ForMember(dest => dest.ShippingClass, opt => opt.Ignore())
            .ForMember(dest => dest.Language, opt => opt.MapFrom(src => src.Language));
    }
}
