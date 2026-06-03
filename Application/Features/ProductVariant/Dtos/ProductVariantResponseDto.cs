namespace Application.Features.ProductVariant.Dtos;

public class ProductVariantResponseDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }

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
    public string? ColorName { get; set; }

    public Guid? SizeId { get; set; }
    public string? SizeName { get; set; }

    public Guid? MaterialId { get; set; }
    public string? MaterialName { get; set; }

    public Guid? UnitId { get; set; }
    public string? UnitName { get; set; }

    public Guid? UnitOfMeasureId { get; set; }
    public string? UnitOfMeasureName { get; set; }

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
    public bool IsActive { get; set; }
    public bool IsDefault { get; set; }
    public int? DisplayOrder { get; set; }

    // Übersetzungen
    public string Name { get; set; } = string.Empty;
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }

    // Attribute Values
    public List<ProductVariantAttributeValueResponseDto> Attributes { get; set; } = new();
}
