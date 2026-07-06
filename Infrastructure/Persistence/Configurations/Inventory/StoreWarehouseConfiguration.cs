using Domain.Entities.Inventory;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Inventory;

public class StoreWarehouseConfiguration : IEntityTypeConfiguration<StoreWarehouse>
{
    public void Configure(EntityTypeBuilder<StoreWarehouse> builder)
    {
        builder.ToTable("StoreWarehouses");

        builder.HasKey(sw => sw.Id);

        builder.HasIndex(sw => new { sw.StoreId, sw.WarehouseId })
            .IsUnique();

        builder.Property(sw => sw.Priority)
            .HasDefaultValue(1);

        builder.Property(sw => sw.IsActive)
            .HasDefaultValue(true);

        builder.HasOne(sw => sw.Store)
            .WithMany(s => s.StoreWarehouses)
            .HasForeignKey(sw => sw.StoreId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(sw => sw.Warehouse)
            .WithMany(w => w.StoreWarehouses)
            .HasForeignKey(sw => sw.WarehouseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

