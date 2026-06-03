namespace Application.Dtos;

public class CreateVariantStockDto
{
    public Guid WarehouseId { get; set; }
    public int Quantity { get; set; }
}
