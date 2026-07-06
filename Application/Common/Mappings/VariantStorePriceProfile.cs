using Application.Features.VariantStorePrice.Commands.CreateVariantStorePrice;
using Application.Features.VariantStorePrice.Commands.UpdateVariantStorePrice;
using Application.Features.VariantStorePrice.Dtos;
using AutoMapper;
using Domain.Entities.Stores;

namespace Application.Common.Mappings;

public sealed class VariantStorePriceProfile : Profile
{
    public VariantStorePriceProfile()
    {
        // Entity → ResponseDto
        CreateMap<VariantStorePrice, VariantStorePriceResponseDto>();

        // CreateCommand → Entity
        CreateMap<CreateVariantStorePriceCommand, VariantStorePrice>();

        // UpdateCommand → Entity
        CreateMap<UpdateVariantStorePriceCommand, VariantStorePrice>();
    }
}
