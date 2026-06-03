namespace Application.Dtos;

public class CreateVariantStorePriceDto
{
    public Guid StoreId { get; set; }
    public decimal Price { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public decimal? CostPrice { get; set; }
    public bool IsActive { get; set; } = true;
}
