using Domain.Entities.Inventory;

namespace Domain.Entities.Stores;

public class Store
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<ProductStore> ProductStores { get; set; } = new List<ProductStore>();
    public ICollection<StoreWarehouse> StoreWarehouses { get; set; } = new List<StoreWarehouse>();
    public ICollection<VariantStorePrice> VariantStorePrices { get; set; } = new List<VariantStorePrice>();
}

