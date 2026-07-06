using Application.Features.Brand.Commands.CreateBrand;
using Application.Features.Brand.Commands.UpdateBrand;
using Application.Features.Brand.Dtos;
using AutoMapper;
using Domain.Entities.Classification;

namespace Application.Common.Mappings;

public class BrandProfile : Profile
{
    public BrandProfile()
    {
        // =========================
        // Brand → DTO
        // =========================
        CreateMap<Brand, BrandResponseDto>()
            .ForMember(d => d.Name,
                o => o.MapFrom(s =>
                    s.Translation != null
                        ? s.Translation.Name
                        : string.Empty))

            .ForMember(d => d.Description,
                o => o.MapFrom(s =>
                    s.Translation != null
                        ? s.Translation.Description
                        : null))

            .ForMember(d => d.MetaTitle,
                o => o.MapFrom(s =>
                    s.Translation != null
                        ? s.Translation.MetaTitle
                        : null))

            .ForMember(d => d.MetaDescription,
                o => o.MapFrom(s =>
                    s.Translation != null
                        ? s.Translation.MetaDescription
                        : null));

        // =========================
        // CreateBrand → Brand
        // =========================
        CreateMap<CreateBrandCommand, Brand>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.Translations, o => o.Ignore())
            .ForMember(d => d.Products, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.UpdatedAt, o => o.Ignore());

        // =========================
        // CreateBrand → Translation
        // =========================
        CreateMap<CreateBrandCommand, BrandTranslation>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.BrandId, o => o.Ignore())
            .ForMember(d => d.Brand, o => o.Ignore())
            .ForMember(d => d.Language, o => o.MapFrom(s => s.Language))
            .ForMember(d => d.Name, o => o.MapFrom(s => s.Name))
            .ForMember(d => d.Description, o => o.MapFrom(s => s.Description))
            .ForMember(d => d.MetaTitle, o => o.MapFrom(s => s.MetaTitle))
            .ForMember(d => d.MetaDescription, o => o.MapFrom(s => s.MetaDescription));

        // =========================
        // UpdateBrand → Brand
        // =========================
        CreateMap<UpdateBrandCommand, Brand>()
            .ForMember(d => d.Translations, o => o.Ignore())
            .ForMember(d => d.Products, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.UpdatedAt, o => o.Ignore());

        // =========================
        // UpdateBrand → Translation
        // =========================
        CreateMap<UpdateBrandCommand, BrandTranslation>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.BrandId, o => o.Ignore())
            .ForMember(d => d.Brand, o => o.Ignore())
            .ForMember(d => d.Language, o => o.MapFrom(s => s.Language))
            .ForMember(d => d.Name, o => o.MapFrom(s => s.Name))
            .ForMember(d => d.Description, o => o.MapFrom(s => s.Description))
            .ForMember(d => d.MetaTitle, o => o.MapFrom(s => s.MetaTitle))
            .ForMember(d => d.MetaDescription, o => o.MapFrom(s => s.MetaDescription));
    }
}