using Application.Features.ProductVariant.Commands.CreateProductVariant;
using Application.Features.ProductVariant.Commands.UpdateProductVariant;
using Application.Features.ProductVariant.Dtos;
using AutoMapper;
using Domain.Entities.Catalog;
using Domain.Enums;

namespace Application.Common.Mappings;

public class ProductVariantProfile : Profile
{
    public ProductVariantProfile()
    {
        //
        // CREATE
        //
        CreateMap<CreateProductVariantCommand, ProductVariant>()
            .ForMember(x => x.Id, opt => opt.Ignore())
            .ForMember(x => x.Translations, opt => opt.Ignore())
            .ForMember(x => x.Attributes, opt => opt.Ignore())
            .ForMember(x => x.Stocks, opt => opt.Ignore())
            .ForMember(x => x.TierPrices, opt => opt.Ignore())
            .ForMember(x => x.StorePrices, opt => opt.Ignore())
            .ForMember(x => x.VariantImages, opt => opt.Ignore())
            .ForMember(x => x.OrderItems, opt => opt.Ignore())
            .ForMember(x => x.CreatedAt, opt => opt.Ignore())
            .ForMember(x => x.UpdatedAt, opt => opt.Ignore());


        //
        // UPDATE
        //
        CreateMap<UpdateProductVariantCommand, ProductVariant>()
            .ForMember(x => x.Translations, opt => opt.Ignore())
            .ForMember(x => x.Attributes, opt => opt.Ignore())
            .ForMember(x => x.Stocks, opt => opt.Ignore())
            .ForMember(x => x.TierPrices, opt => opt.Ignore())
            .ForMember(x => x.StorePrices, opt => opt.Ignore())
            .ForMember(x => x.VariantImages, opt => opt.Ignore())
            .ForMember(x => x.OrderItems, opt => opt.Ignore())
            .ForMember(x => x.CreatedAt, opt => opt.Ignore())
            .ForMember(x => x.UpdatedAt, opt => opt.Ignore());


        //
        // RESPONSE (CLEAN)
        //
        CreateMap<ProductVariant, ProductVariantResponseDto>();
    }
}
