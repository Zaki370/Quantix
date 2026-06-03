namespace Application.Dtos;

public class CreateProductVariantDto
{
    public string? Sku { get; set; }

    public decimal Price { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public decimal? CostPrice { get; set; }

    public Guid? ColorId { get; set; }
    public Guid? SizeId { get; set; }
    public Guid? MaterialId { get; set; }
    public Guid? UnitId { get; set; }

    public bool IsDefault { get; set; }
    public int? DisplayOrder { get; set; }

    public List<CreateVariantStorePriceDto> StorePrices { get; set; } = new();
    public List<CreateVariantStockDto> Stocks { get; set; } = new();
    public List<CreateTierPriceDto> TierPrices { get; set; } = new();
    public List<CreateVariantImageDto> Images { get; set; } = new();
}
