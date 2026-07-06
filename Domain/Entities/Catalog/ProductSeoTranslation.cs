using Domain.Enums;

namespace Domain.Entities.Catalog;

public class ProductSeoTranslation
{
    public Guid Id { get; set; }
    public Guid SeoId { get; set; }

    public Language Language { get; set; } = Language.Fr;
    public string MetaTitle { get; set; } = default!;
    public string MetaDescription { get; set; } = default!;
}
