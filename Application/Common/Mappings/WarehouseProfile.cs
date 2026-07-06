using Application.Features.Warehouse.Commads.CreateWarehouse;
using Application.Features.Warehouse.Commads.UpdateWarehouse;
using Application.Features.Warehouse.Dtos;
using AutoMapper;
using Domain.Entities.Inventory;
using Domain.Enums;

namespace Application.Common.Mappings;

public class WarehouseProfile : Profile
{
    public WarehouseProfile()
    {
        //
        // Warehouse → WarehouseResponseDto (mit Fallback)
        //
        CreateMap<Warehouse, WarehouseResponseDto>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom((src, dest, _, ctx) =>
            {
                var lang = (Language)ctx.Items["lang"];
                var translation = src.Translations
                    .FirstOrDefault(t => t.Language == lang)
                    ?? src.Translations.First();

                return translation.Name;
            }))
            .ForMember(dest => dest.Description, opt => opt.MapFrom((src, dest, _, ctx) =>
            {
                var lang = (Language)ctx.Items["lang"];
                var translation = src.Translations
                    .FirstOrDefault(t => t.Language == lang)
                    ?? src.Translations.First();

                return translation.Description;
            }))
            .ForMember(dest => dest.Language, opt => opt.MapFrom((src, dest, _, ctx) =>
            {
                return (Language)ctx.Items["lang"];
            }));


        //
        // CreateWarehouseCommand → Warehouse
        //
        CreateMap<CreateWarehouseCommand, Warehouse>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.Stocks, opt => opt.Ignore())
            .ForMember(dest => dest.StoreWarehouses, opt => opt.Ignore())
            .ForMember(dest => dest.Address, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());


        //
        // CreateWarehouseCommand → WarehouseTranslation
        //
        CreateMap<CreateWarehouseCommand, WarehouseTranslation>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.WarehouseId, opt => opt.Ignore())
            .ForMember(dest => dest.Warehouse, opt => opt.Ignore())
            .ForMember(dest => dest.Language, opt => opt.MapFrom(src => src.Language));


        //
        // UpdateWarehouseCommand → Warehouse
        //
        CreateMap<UpdateWarehouseCommand, Warehouse>()
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.Stocks, opt => opt.Ignore())
            .ForMember(dest => dest.StoreWarehouses, opt => opt.Ignore())
            .ForMember(dest => dest.Address, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());


        //
        // UpdateWarehouseCommand → WarehouseTranslation
        //
        CreateMap<UpdateWarehouseCommand, WarehouseTranslation>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.WarehouseId, opt => opt.Ignore())
            .ForMember(dest => dest.Warehouse, opt => opt.Ignore())
            .ForMember(dest => dest.Language, opt => opt.MapFrom(src => src.Language));
    }
}
