namespace Application.Features.ProductVariant.Dtos;

public class ProductVariantResponseDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }

    public string Sku { get; set; } = string.Empty;
    public string? Gtin { get; set; }
    public string? Mpn { get; set; }

    public string? Barcode { get; set; }
    public string? BarcodeType { get; set; }
    public string? BarcodeImageUrl { get; set; }

    public decimal Price { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public decimal? CostPrice { get; set; }

    public Guid? ColorId { get; set; }
    public string? ColorName { get; set; }

    public Guid? SizeId { get; set; }
    public string? SizeName { get; set; }

    public Guid? MaterialId { get; set; }
    public string? MaterialName { get; set; }

    public Guid? UnitId { get; set; }
    public string? UnitName { get; set; }

    public decimal? Weight { get; set; }
    public decimal? Length { get; set; }
    public decimal? Width { get; set; }
    public decimal? Height { get; set; }

    public int? LeadTimeDays { get; set; }

    public int? MinStock { get; set; }
    public int? MaxStock { get; set; }
    public int? SafetyStock { get; set; }
    public int? ReorderPoint { get; set; }

    public bool IsActive { get; set; }
    public bool IsDefault { get; set; }

    public int? DisplayOrder { get; set; }

    public List<ProductVariantAttributeValueResponseDto> Attributes { get; set; } = new();
}