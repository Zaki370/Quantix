using Domain.Enums;

namespace Domain.Entities.Stores;

public class ProductStoreTranslation
{
    public Guid Id { get; set; }

    public Guid ProductStoreId { get; set; }
    public ProductStore ProductStore { get; set; } = null!;

    public Language Language { get; set; } = Language.De;

    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    public string? MetaKeywords { get; set; }
}
