namespace Application.Dtos;

public class AdminOrderDto
{
    public Guid Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;

    public decimal Subtotal { get; set; }
    public decimal ShippingCost { get; set; }
    public decimal Tax { get; set; }
    public decimal Total { get; set; }

    public string ShippingAddress { get; set; } = string.Empty;
    public string BillingAddress { get; set; } = string.Empty;

    public string PaymentMethod { get; set; } = string.Empty;
    public string? Notes { get; set; }

    public List<OrderItemDto> Items { get; set; } = new();

    public AdminOrderUserDto User { get; set; } = new();
}