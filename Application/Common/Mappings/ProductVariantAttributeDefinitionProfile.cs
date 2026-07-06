using Application.Features.ProductVariantAttributeDefinition.Commands.CreateProductVariantAttributeDefinition;
using Application.Features.ProductVariantAttributeDefinition.Commands.UpdateProductVariantAttributeDefinition;
using Application.Features.ProductVariantAttributeDefinition.Dtos;
using AutoMapper;
using Domain.Entities.Catalog.Attributes;

namespace Application.Common.Mappings;

public class ProductVariantAttributeDefinitionProfile : Profile
{
    public ProductVariantAttributeDefinitionProfile()
    {
        CreateMap<ProductVariantAttributeDefinition, ProductVariantAttributeDefinitionResponseDto>();

        CreateMap<CreateProductVariantAttributeDefinitionCommand, ProductVariantAttributeDefinition>();
        CreateMap<UpdateProductVariantAttributeDefinitionCommand, ProductVariantAttributeDefinition>();
    }
}