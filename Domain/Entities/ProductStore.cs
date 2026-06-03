namespace Domain.Entities;

public class ProductStore
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public Guid StoreId { get; set; }
    public Store Store { get; set; } = null!;

    public bool IsActive { get; set; } = true;

    // Slug bleibt NICHT übersetzt
    public string Slug { get; set; } = string.Empty;

    // SEO → Translations
    public ICollection<ProductStoreTranslation> Translations { get; set; }
        = new List<ProductStoreTranslation>();
}
