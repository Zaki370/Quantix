using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class VariantStockConfiguration : IEntityTypeConfiguration<VariantStock>
{
    public void Configure(EntityTypeBuilder<VariantStock> builder)
    {
        builder.ToTable("VariantStocks");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Quantity)
            .HasDefaultValue(0);

        builder.HasOne(s => s.ProductVariant)
            .WithMany(v => v.Stocks)
            .HasForeignKey(s => s.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(s => s.Warehouse)
            .WithMany(w => w.Stocks)
            .HasForeignKey(s => s.WarehouseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
