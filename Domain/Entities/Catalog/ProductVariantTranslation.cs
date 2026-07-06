using Domain.Enums;

namespace Domain.Entities.Catalog;

public class ProductVariantTranslation
{
    public Guid Id { get; set; }
    public Guid ProductVariantId { get; set; }
    public ProductVariant ProductVariant { get; set; } = null!;
    public Language Language { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
}
