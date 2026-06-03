using Application.Features.Category.Commands.UpdateCategory;
using Application.Features.Category.Dtos;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;

namespace Application.Common.Mappings;

public class CategoryProfile : Profile
{
    public CategoryProfile()
    {
        //
        // COMMAND → ENTITY
        //

        // CreateCategoryCommand → Category
        CreateMap<CreateCategoryCommand, Category>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Slug, opt => opt.Ignore())
            .ForMember(dest => dest.SubCategories, opt => opt.Ignore())
            .ForMember(dest => dest.Products, opt => opt.Ignore())
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

        // UpdateCategoryCommand → Category
        CreateMap<UpdateCategoryCommand, Category>()
            .ForMember(dest => dest.Slug, opt => opt.Ignore())
            .ForMember(dest => dest.SubCategories, opt => opt.Ignore())
            .ForMember(dest => dest.Products, opt => opt.Ignore())
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());


        //
        // COMMAND → TRANSLATION
        //

        // CreateCategoryCommand → CategoryTranslation
        CreateMap<CreateCategoryCommand, CategoryTranslation>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CategoryId, opt => opt.Ignore())
            .ForMember(dest => dest.Category, opt => opt.Ignore())
            .ForMember(dest => dest.Language, opt => opt.MapFrom(src => src.Language));

        // UpdateCategoryCommand → CategoryTranslation
        CreateMap<UpdateCategoryCommand, CategoryTranslation>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CategoryId, opt => opt.Ignore())
            .ForMember(dest => dest.Category, opt => opt.Ignore())
            .ForMember(dest => dest.Language, opt => opt.MapFrom(src => src.Language));


        //
        // ENTITY → RESPONSE DTO (mit Language im MappingContext)
        //

        CreateMap<Category, CategoryResponseDto>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom((src, dest, _, ctx) =>
            {
                var lang = (Language)ctx.Items["lang"];
                var t = src.Translations.FirstOrDefault(x => x.Language == lang)
                        ?? src.Translations.First();
                return t.Name;
            }))
            .ForMember(dest => dest.Description, opt => opt.MapFrom((src, dest, _, ctx) =>
            {
                var lang = (Language)ctx.Items["lang"];
                var t = src.Translations.FirstOrDefault(x => x.Language == lang)
                        ?? src.Translations.First();
                return t.Description;
            }))
            .ForMember(dest => dest.MetaTitle, opt => opt.MapFrom((src, dest, _, ctx) =>
            {
                var lang = (Language)ctx.Items["lang"];
                var t = src.Translations.FirstOrDefault(x => x.Language == lang)
                        ?? src.Translations.First();
                return t.MetaTitle;
            }))
            .ForMember(dest => dest.MetaDescription, opt => opt.MapFrom((src, dest, _, ctx) =>
            {
                var lang = (Language)ctx.Items["lang"];
                var t = src.Translations.FirstOrDefault(x => x.Language == lang)
                        ?? src.Translations.First();
                return t.MetaDescription;
            }));
    }
}
