namespace Domain.Entities;

public class Product
{
    public Guid Id { get; set; }

    public Guid? CategoryId { get; set; }
    public Category? Category { get; set; }
    public Guid? SubCategoryId { get; set; }
    public SubCategory? SubCategory { get; set; }

    public string? TaricCode { get; set; }
    public string? CustomsTariffNumber { get; set; }
    public string? CountryOfOrigin { get; set; }

    public int VatRate { get; set; } = 19;
    public bool IsVatExempt { get; set; }

    public string? MainImageUrl { get; set; }
    public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();

    public string Slug { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
    public bool IsNew { get; set; }
    public bool IsBestseller { get; set; }
    public DateTime? AvailableFrom { get; set; }
    public DateTime? AvailableUntil { get; set; }

    public ICollection<ProductSafety> Safeties { get; set; } = new List<ProductSafety>();
    public ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();
    public ICollection<ProductOption> Options { get; set; } = new List<ProductOption>();
    public ICollection<ProductStore> ProductStores { get; set; } = new List<ProductStore>();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public List<string> GalleryImageUrls { get; set; } = new();
    public List<string> VideoUrls { get; set; } = new();

    public Guid? BrandId { get; set; }
    public Brand? Brand { get; set; }

    public Guid? ShippingClassId { get; set; }
    public ShippingClass? ShippingClass { get; set; }

    public Guid? TaxClassId { get; set; }
    public TaxClass? TaxClass { get; set; }

    public ICollection<ProductTag> ProductTags { get; set; } = new List<ProductTag>();
    public ICollection<ProductCollection> ProductCollections { get; set; } = new List<ProductCollection>();
    public ICollection<ProductTranslation> Translations { get; set; } = new List<ProductTranslation>();
}
