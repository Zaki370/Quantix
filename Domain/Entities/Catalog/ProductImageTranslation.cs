using Domain.Enums;

namespace Domain.Entities.Catalog;

public class ProductImageTranslation
{
    public Guid Id { get; set; }

    public Guid ProductImageId { get; set; }
    public ProductImage ProductImage { get; set; } = null!;

    public Language Language { get; set; } = Language.Fr;

    public string? AltText { get; set; }
}