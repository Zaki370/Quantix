namespace Domain.Entities;

public class ProductVariant
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Product Product { get; set; }

    // SKU & Identifikation
    public string Sku { get; set; } = string.Empty;
    public string? Gtin { get; set; }
    public string? Mpn { get; set; }

    // Barcode
    public string? Barcode { get; set; }
    public string? BarcodeType { get; set; }
    public string? BarcodeImageUrl { get; set; }

    // Preise
    public decimal Price { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public decimal? CostPrice { get; set; }
    public decimal? Margin { get; set; }

    // GUID Attribute
    public Guid? ColorId { get; set; }
    public Color? Color { get; set; }

    public Guid? SizeId { get; set; }
    public Size? Size { get; set; }

    public Guid? MaterialId { get; set; }
    public Material? Material { get; set; }

    public Guid? UnitId { get; set; }
    public Unit? Unit { get; set; }

    public Guid? UnitOfMeasureId { get; set; }
    public Unit? UnitOfMeasure { get; set; }

    // Versand & Logistik
    public decimal? Weight { get; set; }
    public decimal? Length { get; set; }
    public decimal? Width { get; set; }
    public decimal? Height { get; set; }
    public decimal? Volume { get; set; }
    public int? LeadTimeDays { get; set; }

    // Lager
    public int? MinStock { get; set; }
    public int? MaxStock { get; set; }
    public int? SafetyStock { get; set; }
    public int? ReorderPoint { get; set; }


    // Status
    public bool IsActive { get; set; } = true;
    public bool IsDefault { get; set; }
    public int? DisplayOrder { get; set; }

    // Zeitstempel
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation
    public ICollection<VariantStock> Stocks { get; set; } = new List<VariantStock>();
    public ICollection<VariantTierPrice> TierPrices { get; set; } = new List<VariantTierPrice>();
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public ICollection<VariantStorePrice> StorePrices { get; set; } = new List<VariantStorePrice>();
    public ICollection<VariantImage> VariantImages { get; set; } = new List<VariantImage>();
    public ICollection<ProductVariantAttributeValue> Attributes { get; set; } = new List<ProductVariantAttributeValue>();
    public ICollection<ProductVariantTranslation> Translations { get; set; } = new List<ProductVariantTranslation>();
}
