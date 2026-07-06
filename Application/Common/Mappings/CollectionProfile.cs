using Application.Features.Collection.Commands.CreateCollection;
using Application.Features.Collection.Commands.UpdateCollection;
using Application.Features.Collection.Dtos;
using AutoMapper;
using Domain.Entities.Catalog;

namespace Application.Common.Mappings;

public class CollectionProfile : Profile
{
    public CollectionProfile()
    {
        // =========================
        // Collection → DTO
        // =========================
        CreateMap<Collection, CollectionResponseDto>()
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
        // CreateCollection → Collection
        // =========================
        CreateMap<CreateCollectionCommand, Collection>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.Translations, o => o.Ignore())
            .ForMember(d => d.ProductCollections, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.UpdatedAt, o => o.Ignore());

        // =========================
        // CreateCollection → Translation
        // =========================
        CreateMap<CreateCollectionCommand, CollectionTranslation>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CollectionId, o => o.Ignore())
            .ForMember(d => d.Collection, o => o.Ignore())
            .ForMember(d => d.Language, o => o.MapFrom(s => s.Language))
            .ForMember(d => d.Name, o => o.MapFrom(s => s.Name))
            .ForMember(d => d.Description, o => o.MapFrom(s => s.Description));

        // =========================
        // UpdateCollection → Collection
        // =========================
        CreateMap<UpdateCollectionCommand, Collection>()
            .ForMember(d => d.Translations, o => o.Ignore())
            .ForMember(d => d.ProductCollections, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.UpdatedAt, o => o.Ignore());

        // =========================
        // UpdateCollection → Translation
        // =========================
        CreateMap<UpdateCollectionCommand, CollectionTranslation>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CollectionId, o => o.Ignore())
            .ForMember(d => d.Collection, o => o.Ignore())
            .ForMember(d => d.Language, o => o.MapFrom(s => s.Language))
            .ForMember(d => d.Name, o => o.MapFrom(s => s.Name))
            .ForMember(d => d.Description, o => o.MapFrom(s => s.Description));
    }
}