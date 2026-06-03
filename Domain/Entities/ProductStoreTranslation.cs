namespace Domain.Entities;

public class ProductStoreTranslation
{
    public Guid Id { get; set; }

    public Guid ProductStoreId { get; set; }
    public ProductStore ProductStore { get; set; } = null!;

    public string Language { get; set; } = "de";

    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    public string? MetaKeywords { get; set; }
}
