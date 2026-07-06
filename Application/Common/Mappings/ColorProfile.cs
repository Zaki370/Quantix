using Application.Features.Color.Commands.CreateColor;
using Application.Features.Color.Commands.UpdateColor;
using Application.Features.Color.Dtos;
using AutoMapper;
using Domain.Entities.Classification;

namespace Application.Common.Mappings;

public class ColorProfile : Profile
{
    public ColorProfile()
    {
        // =========================
        // Color → DTO
        // =========================
        CreateMap<Color, ColorResponseDto>()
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
        // CreateColor → Color
        // =========================
        CreateMap<CreateColorCommand, Color>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.Translations, o => o.Ignore())
            .ForMember(d => d.ProductVariants, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.UpdatedAt, o => o.Ignore());

        // =========================
        // CreateColor → Translation
        // =========================
        CreateMap<CreateColorCommand, ColorTranslation>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.ColorId, o => o.Ignore())
            .ForMember(d => d.Color, o => o.Ignore())
            .ForMember(d => d.Language, o => o.MapFrom(s => s.Language))
            .ForMember(d => d.Name, o => o.MapFrom(s => s.Name));

        // =========================
        // UpdateColor → Color
        // =========================
        CreateMap<UpdateColorCommand, Color>()
            .ForMember(d => d.Translations, o => o.Ignore())
            .ForMember(d => d.ProductVariants, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.UpdatedAt, o => o.Ignore());

        // =========================
        // UpdateColor → Translation
        // =========================
        CreateMap<UpdateColorCommand, ColorTranslation>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.ColorId, o => o.Ignore())
            .ForMember(d => d.Color, o => o.Ignore())
            .ForMember(d => d.Language, o => o.MapFrom(s => s.Language))
            .ForMember(d => d.Name, o => o.MapFrom(s => s.Name));
    }
}