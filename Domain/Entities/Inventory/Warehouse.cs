using Domain.Entities.Customers;

namespace Domain.Entities.Inventory;

public class Warehouse
{
    public Guid Id { get; set; }

    // Non-translatable fields
    public string? Code { get; set; }
    public string? Location { get; set; }
    public bool IsActive { get; set; } = true;

    // Address (universal Address entity)
    public Guid? AddressId { get; set; }
    public Address? Address { get; set; }

    public ICollection<VariantStock> Stocks { get; set; } = new List<VariantStock>();
    public ICollection<StoreWarehouse> StoreWarehouses { get; set; } = new List<StoreWarehouse>();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Translatable
    public ICollection<WarehouseTranslation> Translations { get; set; } = new List<WarehouseTranslation>();
}
