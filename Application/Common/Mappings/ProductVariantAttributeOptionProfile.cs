using Application.Features.ProductVariantAttributeOption.Commands.CreateProductVariantAttributeOption;
using Application.Features.ProductVariantAttributeOption.Commands.UpdateProductVariantAttributeOption;
using Application.Features.ProductVariantAttributeOption.Dtos;
using AutoMapper;
using Domain.Entities.Catalog.Attributes;

namespace Application.Common.Mappings;

public class ProductVariantAttributeOptionProfile : Profile
{
    public ProductVariantAttributeOptionProfile()
    {
        CreateMap<ProductVariantAttributeOption, ProductVariantAttributeOptionResponseDto>();

        CreateMap<CreateProductVariantAttributeOptionCommand, ProductVariantAttributeOption>();
        CreateMap<UpdateProductVariantAttributeOptionCommand, ProductVariantAttributeOption>();
    }
}
