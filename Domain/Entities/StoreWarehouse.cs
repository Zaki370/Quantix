namespace Domain.Entities;

public class StoreWarehouse
{
    public Guid Id { get; set; }

    public Guid StoreId { get; set; }
    public Store Store { get; set; } = null!;

    public Guid WarehouseId { get; set; }
    public Warehouse Warehouse { get; set; } = null!;

    public int Priority { get; set; } = 1;   // 1 = bevorzugt
    public bool IsActive { get; set; } = true;
}
