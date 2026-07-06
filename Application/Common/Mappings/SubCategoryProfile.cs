using Application.Features.SubCategory.Commands.CreateSubCategory;
using Application.Features.SubCategory.Commands.UpdateSubCategory;
using Application.Features.SubCategory.Dtos;
using AutoMapper;
using Domain.Entities.Classification;
using Domain.Enums;

namespace Application.Common.Mappings;

public class SubCategoryProfile : Profile
{
    public SubCategoryProfile()
    {
        //
        // SubCategory → SubCategoryResponseDto (mit Fallback)
        //
        CreateMap<SubCategory, SubCategoryResponseDto>()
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
            }));


        //
        // CreateSubCategoryCommand → SubCategory
        //
        CreateMap<CreateSubCategoryCommand, SubCategory>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.Products, opt => opt.Ignore())
            .ForMember(dest => dest.Category, opt => opt.Ignore()); // Navigation
            


        //
        // CreateSubCategoryCommand → SubCategoryTranslation
        //
        CreateMap<CreateSubCategoryCommand, SubCategoryTranslation>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.SubCategoryId, opt => opt.Ignore())
            .ForMember(dest => dest.SubCategory, opt => opt.Ignore())
            .ForMember(dest => dest.Language, opt => opt.MapFrom(src => src.Language));


        //
        // UpdateSubCategoryCommand → SubCategory
        //
        CreateMap<UpdateSubCategoryCommand, SubCategory>()
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.Products, opt => opt.Ignore())
            .ForMember(dest => dest.Category, opt => opt.Ignore()); // Navigation


        //
        // UpdateSubCategoryCommand → SubCategoryTranslation
        //
        CreateMap<UpdateSubCategoryCommand, SubCategoryTranslation>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.SubCategoryId, opt => opt.Ignore())
            .ForMember(dest => dest.SubCategory, opt => opt.Ignore())
            .ForMember(dest => dest.Language, opt => opt.MapFrom(src => src.Language));
    }
}
