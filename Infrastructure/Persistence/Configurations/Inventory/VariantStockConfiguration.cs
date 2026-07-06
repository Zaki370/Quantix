using Domain.Entities.Inventory;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Inventory;

public class VariantStockConfiguration : IEntityTypeConfiguration<VariantStock>
{
    public void Configure(EntityTypeBuilder<VariantStock> builder)
    {
        builder.ToTable("VariantStocks");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Quantity)
            .HasDefaultValue(0);

        builder.HasIndex(s => s.ProductVariantId);
        builder.HasIndex(s => s.WarehouseId);

        // Beziehung zu ProductVariant
        builder.HasOne(s => s.ProductVariant)
            .WithMany(v => v.Stocks)
            .HasForeignKey(s => s.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);

        // Beziehung zu Warehouse
        builder.HasOne(s => s.Warehouse)
            .WithMany(w => w.Stocks)
            .HasForeignKey(s => s.WarehouseId)
            .OnDelete(DeleteBehavior.Cascade);

        // Beziehung zu Batches
        builder.HasMany(s => s.Batches)
            .WithOne(b => b.VariantStock)
            .HasForeignKey(b => b.VariantStockId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

