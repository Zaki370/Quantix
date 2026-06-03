namespace Application.Dtos;

public class AdminCreateOrderItemDto
{
    public Guid ProductVariantId { get; set; }
    public int Quantity { get; set; }
    public Guid WarehouseId { get; set; }
}