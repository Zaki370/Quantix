namespace Domain.ValueObjects;

public class StockLevel
{
    public int TotalQuantity { get; set; }
    public int AvailableQuantity { get; set; }
    public Dictionary<Guid, int> WarehouseStock { get; set; } = new();
}