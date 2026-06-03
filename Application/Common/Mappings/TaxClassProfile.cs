using Application.Features.TaxClass.Commands.CreateTaxClass;
using Application.Features.TaxClass.Commands.UpdateTaxClass;
using Application.Features.TaxClass.Dtos;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;

namespace Application.Common.Mappings;

public class TaxClassProfile : Profile
{
    public TaxClassProfile()
    {
        //
        // TaxClass → TaxClassResponseDto (mit Fallback)
        //
        CreateMap<TaxClass, TaxClassResponseDto>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom((src, dest, _, ctx) =>
            {
                var lang = (Language)ctx.Items["lang"];
                var langStr = lang.ToString();

                var translation = src.Translations
                    .FirstOrDefault(t => t.Language == langStr)
                    ?? src.Translations.First();

                return translation.Name;
            }))
            .ForMember(dest => dest.Description, opt => opt.MapFrom((src, dest, _, ctx) =>
            {
                var lang = (Language)ctx.Items["lang"];
                var langStr = lang.ToString();

                var translation = src.Translations
                    .FirstOrDefault(t => t.Language == langStr)
                    ?? src.Translations.First();

                return translation.Description;
            }))
            .ForMember(dest => dest.Language, opt => opt.MapFrom((src, dest, _, ctx) =>
            {
                return (Language)ctx.Items["lang"];
            }));


        //
        // CreateTaxClassCommand → TaxClass
        //
        CreateMap<CreateTaxClassCommand, TaxClass>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.Products, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());


        //
        // CreateTaxClassCommand → TaxClassTranslation
        //
        CreateMap<CreateTaxClassCommand, TaxClassTranslation>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.TaxClassId, opt => opt.Ignore())
            .ForMember(dest => dest.TaxClass, opt => opt.Ignore())
            .ForMember(dest => dest.Language, opt => opt.MapFrom(src => src.Language.ToString()));


        //
        // UpdateTaxClassCommand → TaxClass
        //
        CreateMap<UpdateTaxClassCommand, TaxClass>()
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.Products, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());


        //
        // UpdateTaxClassCommand → TaxClassTranslation
        //
        CreateMap<UpdateTaxClassCommand, TaxClassTranslation>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.TaxClassId, opt => opt.Ignore())
            .ForMember(dest => dest.TaxClass, opt => opt.Ignore())
            .ForMember(dest => dest.Language, opt => opt.MapFrom(src => src.Language.ToString()));
    }
}