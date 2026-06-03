namespace Application.Features.VariantStorePrice.Dtos;

public sealed class VariantStorePriceResponseDto
{
    public Guid Id { get; set; }

    public Guid ProductVariantId { get; set; }
    public Guid StoreId { get; set; }

    public decimal Price { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public decimal? CostPrice { get; set; }

    public bool IsActive { get; set; }
}
