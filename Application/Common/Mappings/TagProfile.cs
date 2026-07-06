using Application.Features.Tag.Commands.CreateTag;
using Application.Features.Tag.Commands.UpdateTag;
using Application.Features.Tag.Dtos;
using AutoMapper;
using Domain.Entities.Catalog;
using Domain.Enums;

namespace Application.Common.Mappings;

public class TagProfile : Profile
{
    public TagProfile()
    {
        //
        // Tag → TagResponseDto (mit Fallback)
        //
        CreateMap<Tag, TagResponseDto>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom((src, dest, _, ctx) =>
            {
                var lang = (Language)ctx.Items["lang"];

                var translation = src.Translations
                    .FirstOrDefault(t => t.Language == lang)
                    ?? src.Translations.First();

                return translation.Name;
            }));


        //
        // CreateTagCommand → Tag
        //
        CreateMap<CreateTagCommand, Tag>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.ProductTags, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());


        //
        // CreateTagCommand → TagTranslation
        //
        CreateMap<CreateTagCommand, TagTranslation>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.TagId, opt => opt.Ignore())
            .ForMember(dest => dest.Tag, opt => opt.Ignore())
            .ForMember(dest => dest.Language, opt => opt.MapFrom(src => src.Language));


        //
        // UpdateTagCommand → Tag
        //
        CreateMap<UpdateTagCommand, Tag>()
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.ProductTags, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());


        //
        // UpdateTagCommand → TagTranslation
        //
        CreateMap<UpdateTagCommand, TagTranslation>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.TagId, opt => opt.Ignore())
            .ForMember(dest => dest.Tag, opt => opt.Ignore())
            .ForMember(dest => dest.Language, opt => opt.MapFrom(src => src.Language));
    }
}
