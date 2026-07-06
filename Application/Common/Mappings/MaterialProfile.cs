using Application.Features.Material.Commands.CreateMaterial;
using Application.Features.Material.Commands.UpdateMaterial;
using Application.Features.Material.Dtos;
using AutoMapper;
using Domain.Entities.Classification;

namespace Application.Common.Mappings;

public class MaterialProfile : Profile
{
    public MaterialProfile()
    {
        // =========================
        // Material → DTO
        // =========================
        CreateMap<Material, MaterialResponseDto>()
            .ForMember(d => d.Name,
                o => o.MapFrom(s =>
                    s.Translation != null
                        ? s.Translation.Name
                        : string.Empty))

            .ForMember(d => d.Description,
                o => o.MapFrom(s =>
                    s.Translation != null
                        ? s.Translation.Description
                        : null));

        // =========================
        // CreateMaterial → Material
        // =========================
        CreateMap<CreateMaterialCommand, Material>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.Translations, o => o.Ignore())
            .ForMember(d => d.ProductVariants, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.UpdatedAt, o => o.Ignore());

        // =========================
        // CreateMaterial → Translation
        // =========================
        CreateMap<CreateMaterialCommand, MaterialTranslation>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.MaterialId, o => o.Ignore())
            .ForMember(d => d.Material, o => o.Ignore())
            .ForMember(d => d.Language, o => o.MapFrom(s => s.Language))
            .ForMember(d => d.Name, o => o.MapFrom(s => s.Name))
            .ForMember(d => d.Description, o => o.MapFrom(s => s.Description));

        // =========================
        // UpdateMaterial → Material
        // =========================
        CreateMap<UpdateMaterialCommand, Material>()
            .ForMember(d => d.Translations, o => o.Ignore())
            .ForMember(d => d.ProductVariants, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.UpdatedAt, o => o.Ignore());

        // =========================
        // UpdateMaterial → Translation
        // =========================
        CreateMap<UpdateMaterialCommand, MaterialTranslation>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.MaterialId, o => o.Ignore())
            .ForMember(d => d.Material, o => o.Ignore())
            .ForMember(d => d.Language, o => o.MapFrom(s => s.Language))
            .ForMember(d => d.Name, o => o.MapFrom(s => s.Name))
            .ForMember(d => d.Description, o => o.MapFrom(s => s.Description));
    }
}