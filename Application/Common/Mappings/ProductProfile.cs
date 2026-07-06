using Application.Features.Product.Commands.CreateProduct;
using Application.Features.Product.Commands.UpdateProduct;
using Application.Features.Product.Dtos;
using AutoMapper;
using Domain.Entities.Catalog;
using Domain.Enums;

namespace Application.Common.Mappings;

public class ProductProfile : Profile
{
    public ProductProfile()
    {
        //
        // CREATE
        //
        CreateMap<CreateProductCommand, Product>()
            .ForMember(x => x.Id, opt => opt.Ignore())
            .ForMember(x => x.Brand, opt => opt.Ignore())
            .ForMember(x => x.Category, opt => opt.Ignore())
            .ForMember(x => x.SubCategory, opt => opt.Ignore())
            .ForMember(x => x.Translations, opt => opt.Ignore())
            .ForMember(x => x.ProductTags, opt => opt.Ignore())
            .ForMember(x => x.ProductCollections, opt => opt.Ignore())
            .ForMember(x => x.CreatedAt, opt => opt.Ignore())
            .ForMember(x => x.UpdatedAt, opt => opt.Ignore());


        //
        // UPDATE
        //
        CreateMap<UpdateProductCommand, Product>()
            .ForMember(x => x.Brand, opt => opt.Ignore())
            .ForMember(x => x.Category, opt => opt.Ignore())
            .ForMember(x => x.SubCategory, opt => opt.Ignore())
            .ForMember(x => x.Translations, opt => opt.Ignore())
            .ForMember(x => x.ProductTags, opt => opt.Ignore())
            .ForMember(x => x.ProductCollections, opt => opt.Ignore())
            .ForMember(x => x.CreatedAt, opt => opt.Ignore())
            .ForMember(x => x.UpdatedAt, opt => opt.Ignore());


        //
        // RESPONSE
        //
        CreateMap<Product, ProductResponseDto>()
            .ForMember(dest => dest.BrandName, opt => opt.MapFrom((src, _, _, ctx) =>
            {
                var lang = (Language)ctx.Items["lang"];

                var t = src.Brand?.Translations
                    .FirstOrDefault(x => x.Language == lang)
                    ?? src.Brand?.Translations.FirstOrDefault();

                return t?.Name;
            }))
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom((src, _, _, ctx) =>
            {
                var lang = (Language)ctx.Items["lang"];

                var t = src.Category?.Translations
                    .FirstOrDefault(x => x.Language == lang)
                    ?? src.Category?.Translations.FirstOrDefault();

                return t?.Name;
            }))
            .ForMember(dest => dest.SubCategoryName, opt => opt.MapFrom((src, _, _, ctx) =>
            {
                var lang = (Language)ctx.Items["lang"];

                var t = src.SubCategory?.Translations
                    .FirstOrDefault(x => x.Language == lang)
                    ?? src.SubCategory?.Translations.FirstOrDefault();

                return t?.Name;
            }))
            .ForMember(dest => dest.Tags, opt => opt.MapFrom((src, _, _, ctx) =>
            {
                var lang = (Language)ctx.Items["lang"];

                return src.ProductTags
                    .Select(pt =>
                        pt.Tag.Translations
                            .FirstOrDefault(t => t.Language == lang)
                            ?.Name
                        ?? pt.Tag.Slug
                    )
                    .ToList();
            }));
    }
}
