using Application.Features.VariantImage.Commands.CreateVariantImage;
using Application.Features.VariantImage.Commands.UpdateVariantImage;
using Application.Features.VariantImage.Dtos;
using AutoMapper;
using Domain.Entities.Catalog;

namespace Application.Common.Mappings;

public class VariantImageProfile : Profile
{
    public VariantImageProfile()
    {
        CreateMap<CreateVariantImageCommand, ProductVariantImage>();
        CreateMap<UpdateVariantImageCommand, ProductVariantImage>();
        CreateMap<ProductVariantImage, VariantImageResponseDto>();
    }
}

