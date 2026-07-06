using Application.Features.VariantTierPrice.Commands.CreateVariantTierPrice;
using Application.Features.VariantTierPrice.Commands.UpdateVariantTierPrice;
using Application.Features.VariantTierPrice.Dtos;
using AutoMapper;
using Domain.Entities.Stores;

namespace Application.Common.Mappings;

public sealed class VariantTierPriceProfile : Profile
{
    public VariantTierPriceProfile()
    {
        // Entity → ResponseDto
        CreateMap<VariantTierPrice, VariantTierPriceResponseDto>();

        // CreateCommand → Entity
        CreateMap<CreateVariantTierPriceCommand, VariantTierPrice>();

        // UpdateCommand → Entity
        CreateMap<UpdateVariantTierPriceCommand, VariantTierPrice>();
    }
}
