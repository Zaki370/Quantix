using Domain.Enums;

namespace Domain.Entities.Inventory;

public class WarehouseTranslation
{
    public Guid Id { get; set; }

    public Guid WarehouseId { get; set; }
    public Warehouse Warehouse { get; set; } = null!;

    public Language Language { get; set; }

    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
