namespace Application.Dtos;

public class StockByWarehouseDto
{
    public Guid WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public int Priority { get; set; }
}