namespace Application.Dtos;

public sealed class ProductDetailsDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = default!;
    public string? Description { get; init; }

    public List<string> GalleryImageUrls { get; init; } = [];
    public List<string> VideoUrls { get; init; } = [];
    public Dictionary<string, string?> ProductAttributes { get; init; } = [];

    public List<ProductOptionDto> Options { get; init; } = [];
    public List<ProductVariantDto> Variants { get; init; } = [];
}