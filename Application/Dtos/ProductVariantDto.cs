using Domain.Enums;

namespace Application.Dtos;

public sealed class ProductVariantDto
{
    public Guid Id { get; init; }
    public Language Language { get; set; } = Language.Fr;
    public string Sku { get; init; } = string.Empty;

    // Identifikation
    public string? Gtin { get; init; }
    public string? Mpn { get; init; }

    // Barcode
    public string? Barcode { get; init; }
    public string? BarcodeType { get; init; }
    public string? BarcodeImageUrl { get; init; }

    // Preise
    public decimal Price { get; init; }
    public decimal? CompareAtPrice { get; init; }
    public decimal? CostPrice { get; init; }
    public decimal? Margin { get; init; }

    // Referenzen
    public Guid? ColorId { get; init; }
    public Guid? SizeId { get; init; }
    public Guid? MaterialId { get; init; }
    public Guid? UnitId { get; init; }
    public Guid? UnitOfMeasureId { get; init; }

    // Logistik
    public decimal? Weight { get; init; }
    public decimal? Length { get; init; }
    public decimal? Width { get; init; }
    public decimal? Height { get; init; }
    public decimal? Volume { get; init; }
    public int? LeadTimeDays { get; init; }

    // Lager
    public int? MinStock { get; init; }
    public int? MaxStock { get; init; }
    public int? SafetyStock { get; init; }
    public int? ReorderPoint { get; init; }

    // Flexible JSON‑Attribute
    public Dictionary<string, object?> VariantAttributes { get; init; } = new();

    // Status
    public bool IsActive { get; init; }
    public bool IsDefault { get; init; }
    public int? DisplayOrder { get; init; }

    // SEO
    public string? Name { get; init; }
    public string? MetaTitle { get; init; }
    public string? MetaDescription { get; init; }

    // Navigation
    public List<VariantTierPriceDto> TierPrices { get; init; } = [];
    public List<VariantStorePriceDto> StorePrices { get; init; } = [];
    public List<VariantStockDto> Stocks { get; init; } = [];
    public List<VariantImageDto> Images { get; init; } = [];
}
