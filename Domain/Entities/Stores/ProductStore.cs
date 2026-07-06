using Domain.Entities.Catalog;

namespace Domain.Entities.Stores;

public class ProductStore
{
    public Guid Id { get; set; }

    public Guid ProductVariantId { get; set; }
    public ProductVariant ProductVariant { get; set; } = null!;

    public Guid StoreId { get; set; }
    public Store Store { get; set; } = null!;

    public bool IsActive { get; set; } = true;

    public string Slug { get; set; } = string.Empty;

    public ICollection<ProductStoreTranslation> Translations { get; set; }
        = new List<ProductStoreTranslation>();
}

