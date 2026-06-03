namespace Application.Dtos;

public class OrderRequestDto
{
    public Guid? UserId { get; set; }
    public List<OrderItemRequestDto> Items { get; set; } = new();
    public string? ShippingAddress { get; set; }
    public string? PaymentMethod { get; set; }
    public string? Notes { get; set; }
}