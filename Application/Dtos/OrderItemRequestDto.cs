namespace Application.Dtos;

public class OrderItemRequestDto
{
    public Guid ProductVariantId { get; set; }
    public int Quantity { get; set; }
}