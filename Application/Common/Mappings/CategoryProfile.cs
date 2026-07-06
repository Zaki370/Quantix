using Application.Features.Category.Commands.UpdateCategory;
using Application.Features.Category.Dtos;
using AutoMapper;
using Domain.Entities.Classification;

namespace Application.Common.Mappings;

public class CategoryProfile : Profile
{
    public CategoryProfile()
    {
        // =========================
        // Category → DTO
        // =========================
        CreateMap<Category, CategoryResponseDto>()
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
        // CreateCategory → Category
        // =========================
        CreateMap<CreateCategoryCommand, Category>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.Slug, o => o.Ignore())
            .ForMember(d => d.SubCategories, o => o.Ignore())
            .ForMember(d => d.Products, o => o.Ignore())
            .ForMember(d => d.Translations, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.UpdatedAt, o => o.Ignore());

        // =========================
        // CreateCategory → Translation
        // =========================
        CreateMap<CreateCategoryCommand, CategoryTranslation>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CategoryId, o => o.Ignore())
            .ForMember(d => d.Category, o => o.Ignore())
            .ForMember(d => d.Language, o => o.MapFrom(s => s.Language))
            .ForMember(d => d.Name, o => o.MapFrom(s => s.Name))
            .ForMember(d => d.Description, o => o.MapFrom(s => s.Description))
            .ForMember(d => d.MetaTitle, o => o.MapFrom(s => s.MetaTitle))
            .ForMember(d => d.MetaDescription, o => o.MapFrom(s => s.MetaDescription));

        // =========================
        // UpdateCategory → Category
        // =========================
        CreateMap<UpdateCategoryCommand, Category>()
            .ForMember(d => d.Slug, o => o.Ignore())
            .ForMember(d => d.SubCategories, o => o.Ignore())
            .ForMember(d => d.Products, o => o.Ignore())
            .ForMember(d => d.Translations, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.UpdatedAt, o => o.Ignore());

        // =========================
        // UpdateCategory → Translation
        // =========================
        CreateMap<UpdateCategoryCommand, CategoryTranslation>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CategoryId, o => o.Ignore())
            .ForMember(d => d.Category, o => o.Ignore())
            .ForMember(d => d.Language, o => o.MapFrom(s => s.Language))
            .ForMember(d => d.Name, o => o.MapFrom(s => s.Name))
            .ForMember(d => d.Description, o => o.MapFrom(s => s.Description))
            .ForMember(d => d.MetaTitle, o => o.MapFrom(s => s.MetaTitle))
            .ForMember(d => d.MetaDescription, o => o.MapFrom(s => s.MetaDescription));
    }
}