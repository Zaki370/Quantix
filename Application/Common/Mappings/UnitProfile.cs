using Application.Features.Unit.Commands.CreateUnit;
using Application.Features.Unit.Commands.UpdateUnit;
using Application.Features.Unit.Dtos;
using AutoMapper;
using Domain.Entities.Classification;
using Domain.Enums;

namespace Application.Common.Mappings;

public class UnitProfile : Profile
{
    public UnitProfile()
    {
        //
        // Unit → UnitResponseDto (mit Fallback)
        //
        CreateMap<Unit, UnitResponseDto>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom((src, dest, _, ctx) =>
            {
                var lang = (Language)ctx.Items["lang"];

                var translation = src.Translations
                    .FirstOrDefault(t => t.Language == lang)
                    ?? src.Translations.First();

                return translation.Name;
            }))
            .ForMember(dest => dest.Language, opt => opt.MapFrom((src, dest, _, ctx) =>
            {
                return (Language)ctx.Items["lang"];
            }));


        //
        // CreateUnitCommand → Unit
        //
        CreateMap<CreateUnitCommand, Unit>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.ProductVariants, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());


        //
        // CreateUnitCommand → UnitTranslation
        //
        CreateMap<CreateUnitCommand, UnitTranslation>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.UnitId, opt => opt.Ignore())
            .ForMember(dest => dest.Unit, opt => opt.Ignore())
            .ForMember(dest => dest.Language, opt => opt.MapFrom(src => src.Language));


        //
        // UpdateUnitCommand → Unit
        //
        CreateMap<UpdateUnitCommand, Unit>()
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.ProductVariants, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());


        //
        // UpdateUnitCommand → UnitTranslation
        //
        CreateMap<UpdateUnitCommand, UnitTranslation>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.UnitId, opt => opt.Ignore())
            .ForMember(dest => dest.Unit, opt => opt.Ignore())
            .ForMember(dest => dest.Language, opt => opt.MapFrom(src => src.Language));
    }
}
