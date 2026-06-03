namespace Application.Dtos;

public sealed class UpdateProductVariantDto
{
    public Guid? Id { get; init; } // null = neu
    public string Sku { get; init; } = string.Empty;

    public string? Gtin { get; init; }
    public string? Mpn { get; init; }

    public string? Barcode { get; init; }
    public string? BarcodeType { get; init; }
    public string? BarcodeImageUrl { get; init; }

    public decimal Price { get; init; }
    public decimal? CompareAtPrice { get; init; }
    public decimal? CostPrice { get; init; }
    public decimal? Margin { get; init; }

    public Guid? ColorId { get; init; }
    public Guid? SizeId { get; init; }
    public Guid? MaterialId { get; init; }
    public Guid? UnitId { get; init; }
    public Guid? UnitOfMeasureId { get; init; }

    public decimal? Weight { get; init; }
    public decimal? Length { get; init; }
    public decimal? Width { get; init; }
    public decimal? Height { get; init; }
    public decimal? Volume { get; init; }
    public int? LeadTimeDays { get; init; }

    public int? MinStock { get; init; }
    public int? MaxStock { get; init; }
    public int? SafetyStock { get; init; }
    public int? ReorderPoint { get; init; }

    public Dictionary<string, object?> VariantAttributes { get; init; } = [];

    public bool IsActive { get; init; }
    public bool IsDefault { get; init; }
    public int? DisplayOrder { get; init; }

    public string? MetaTitle { get; init; }
    public string? MetaDescription { get; init; }

    public List<UpdateVariantTierPriceDto> TierPrices { get; init; } = [];
    public List<UpdateVariantStorePriceDto> StorePrices { get; init; } = [];
    public List<UpdateVariantStockDto> Stocks { get; init; } = [];
    public List<UpdateVariantImageDto> Images { get; init; } = [];
}
