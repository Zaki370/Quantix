using Application.Features.ProductVariant.Commands.CreateProductVariant;
using Application.Features.ProductVariant.Commands.UpdateProductVariant;
using Application.Features.ProductVariant.Dtos;
using AutoMapper;
using Domain.Entities;

namespace Application.Common.Mappings;

public class ProductVariantProfile : Profile
{
    public ProductVariantProfile()
    {
        CreateMap<CreateProductVariantCommand, ProductVariant>();
        CreateMap<UpdateProductVariantCommand, ProductVariant>();

        CreateMap<ProductVariant, ProductVariantResponseDto>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom((src, dest, _, ctx) =>
                src.Translations.FirstOrDefault(t =>
                    t.Language.ToString().ToLower() ==
                    ctx.Items["lang"]!.ToString()!.ToLower()
                )?.Name ?? string.Empty
            ))
            .ForMember(dest => dest.MetaTitle, opt => opt.MapFrom((src, dest, _, ctx) =>
                src.Translations.FirstOrDefault(t =>
                    t.Language.ToString().ToLower() ==
                    ctx.Items["lang"]!.ToString()!.ToLower()
                )?.MetaTitle
            ))
            .ForMember(dest => dest.MetaDescription, opt => opt.MapFrom((src, dest, _, ctx) =>
                src.Translations.FirstOrDefault(t =>
                    t.Language.ToString().ToLower() ==
                    ctx.Items["lang"]!.ToString()!.ToLower()
                )?.MetaDescription
            ));
    }
}
