using Domain.Entities.Inventory;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Inventory;

public class WarehouseConfiguration : IEntityTypeConfiguration<Warehouse>
{
    public void Configure(EntityTypeBuilder<Warehouse> builder)
    {
        builder.ToTable("Warehouses");

        builder.HasKey(w => w.Id);

        builder.Property(w => w.Code)
            .HasMaxLength(50);

        builder.Property(w => w.Location)
            .HasMaxLength(255);

        builder.Property(w => w.IsActive)
            .HasDefaultValue(true);

        builder.Property(w => w.CreatedAt)
            .HasDefaultValueSql("NOW()");

        builder.HasIndex(w => w.Code);
        builder.HasIndex(w => w.IsActive);

        // TRANSLATIONS
        builder.HasMany(w => w.Translations)
            .WithOne(t => t.Warehouse)
            .HasForeignKey(t => t.WarehouseId)
            .OnDelete(DeleteBehavior.Cascade);

        // STOCKS
        builder.HasMany(w => w.Stocks)
            .WithOne(s => s.Warehouse)
            .HasForeignKey(s => s.WarehouseId)
            .OnDelete(DeleteBehavior.Cascade);

        // STORE-WAREHOUSES
        builder.HasMany(w => w.StoreWarehouses)
            .WithOne(sw => sw.Warehouse)
            .HasForeignKey(sw => sw.WarehouseId)
            .OnDelete(DeleteBehavior.Cascade);

        // ADDRESS
        builder.HasOne(w => w.Address)
            .WithMany()
            .HasForeignKey(w => w.AddressId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
