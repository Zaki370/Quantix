using Domain.Enums;

namespace Application.Dtos;

public sealed class UpdateProductDto
{
    public Language Language { get; set; } = Language.Fr;
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string? ShortDescription { get; set; }
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    public string? MetaKeywords { get; set; }

    public List<string> GalleryImageUrls { get; init; } = [];
    public List<string> VideoUrls { get; init; } = [];

    public Dictionary<string, object?> ProductAttributes { get; init; } = [];

    public List<UpdateProductOptionDto> Options { get; init; } = [];
    public List<UpdateProductVariantDto> Variants { get; init; } = [];
    public List<UpdateProductStoreDto> ProductStores { get; init; } = [];
    public List<UpdateProductImageDto> Images { get; init; } = [];

}
