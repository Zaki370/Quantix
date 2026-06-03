using Application.Features.Product.Commands.CreateProduct;
using Application.Features.Product.Commands.UpdateProduct;
using Application.Features.Product.Dtos;
using AutoMapper;
using Domain.Entities;

namespace Application.Common.Mappings;

public class ProductProfile : Profile
{
    public ProductProfile()
    {
        CreateMap<CreateProductCommand, Product>();
        CreateMap<UpdateProductCommand, Product>();

        CreateMap<Product, ProductResponseDto>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom((src, dest, _, ctx) =>
                src.Translations.FirstOrDefault(t =>
                    t.Language.ToString().ToLower() ==
                    ctx.Items["lang"]!.ToString()!.ToLower()
                )?.Name ?? string.Empty
            ))
            .ForMember(dest => dest.ShortDescription, opt => opt.MapFrom((src, dest, _, ctx) =>
                src.Translations.FirstOrDefault(t =>
                    t.Language.ToString().ToLower() ==
                    ctx.Items["lang"]!.ToString()!.ToLower()
                )?.ShortDescription
            ))
            .ForMember(dest => dest.Description, opt => opt.MapFrom((src, dest, _, ctx) =>
                src.Translations.FirstOrDefault(t =>
                    t.Language.ToString().ToLower() ==
                    ctx.Items["lang"]!.ToString()!.ToLower()
                )?.Description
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
            ))
            .ForMember(dest => dest.MetaKeywords, opt => opt.MapFrom((src, dest, _, ctx) =>
                src.Translations.FirstOrDefault(t =>
                    t.Language.ToString().ToLower() ==
                    ctx.Items["lang"]!.ToString()!.ToLower()
                )?.MetaKeywords
            ));
    }
}
