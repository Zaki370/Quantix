using Application.Dtos;
using Application.Features.Store.Commands.CreateStore;
using Application.Features.Store.Commands.UpdateStore;
using AutoMapper;
using Domain.Entities.Stores;

namespace Application.Common.Mappings;

public class StoreProfile : Profile
{
    public StoreProfile()
    {
        CreateMap<CreateStoreCommand, Store>();
        CreateMap<UpdateStoreCommand, Store>();
        CreateMap<Store, StoreResponseDto>();
    }
}