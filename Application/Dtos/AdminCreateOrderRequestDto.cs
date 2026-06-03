namespace Application.Dtos;

public class AdminCreateOrderRequestDto
{
    public Guid UserId { get; set; }
    public List<AdminCreateOrderItemDto> Items { get; set; } = new();
    public string? ShippingAddress { get; set; }
    public string? PaymentMethod { get; set; }
    public string? Notes { get; set; }
}