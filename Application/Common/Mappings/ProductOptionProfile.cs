using Application.Features.ProductOption.Dtos;
using Application.Features.ProductOption.Commands.CreateProductOption;
using AutoMapper;
using Domain.Enums;
using Application.Features.ProductOption.Commands.UpdateProductOption;
using Domain.Entities.Catalog;

namespace Application.Common.Mappings;

public sealed class ProductOptionProfile : Profile
{
    public ProductOptionProfile()
    {
        //
        // ProductOption → ProductOptionResponseDto (mit Fallback)
        //
        CreateMap<ProductOption, ProductOptionResponseDto>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom((src, dest, _, ctx) =>
            {
                var lang = (Language)ctx.Items["lang"];

                var translation = src.Translations
                    .FirstOrDefault(t => t.Language == lang)
                    ?? src.Translations.First();

                return translation.Name;
            }))
            .ForMember(dest => dest.Values, opt => opt.MapFrom(src => src.Values));


        //
        // ProductOptionValue → ProductOptionValueResponseDto (mit Fallback)
        //
        CreateMap<ProductOptionValue, ProductOptionValueResponseDto>()
            .ForMember(dest => dest.Value, opt => opt.MapFrom((src, dest, _, ctx) =>
            {
                var lang = (Language)ctx.Items["lang"];

                var translation = src.Translations
                    .FirstOrDefault(t => t.Language == lang)
                    ?? src.Translations.First();

                return translation.Value;
            }));


        //
        // CreateProductOptionCommand → ProductOption
        //
        CreateMap<CreateProductOptionCommand, ProductOption>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.Values, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());


        //
        // CreateProductOptionValueDto → ProductOptionValue
        //
        CreateMap<CreateProductOptionValueDto, ProductOptionValue>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.ProductOptionId, opt => opt.Ignore())
            .ForMember(dest => dest.ProductOption, opt => opt.Ignore())
            .ForMember(dest => dest.Translations, opt => opt.Ignore());


        //
        // UpdateProductOptionCommand → ProductOption
        //
        CreateMap<UpdateProductOptionCommand, ProductOption>()
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.Values, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());


        //
        // UpdateProductOptionValueDto → ProductOptionValue
        //
        CreateMap<UpdateProductOptionValueDto, ProductOptionValue>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.ProductOptionId, opt => opt.Ignore())
            .ForMember(dest => dest.ProductOption, opt => opt.Ignore())
            .ForMember(dest => dest.Translations, opt => opt.Ignore());
    }
}
