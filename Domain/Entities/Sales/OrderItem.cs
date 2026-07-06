namespace Domain.Entities.Sales;

public class OrderItem
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public Guid ProductId { get; set; }
    //public Product Product { get; set; } = null!;
    public Guid ProductVariantId { get; set; }
    //public ProductVariant ProductVariant { get; set; } = null!;
    public string ProductName { get; set; } = string.Empty;
    public string VariantSize { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
}