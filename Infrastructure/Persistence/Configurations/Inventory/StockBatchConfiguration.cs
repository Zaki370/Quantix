using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities.Inventory;

namespace Infrastructure.Persistence.Configurations.Inventory;

public class StockBatchConfiguration : IEntityTypeConfiguration<StockBatch>
{
    public void Configure(EntityTypeBuilder<StockBatch> builder)
    {
        builder.ToTable("StockBatches");

        builder.HasKey(sb => sb.Id);

        // Indizes
        builder.HasIndex(sb => sb.VariantStockId);
        builder.HasIndex(sb => sb.BatchNumber);
        builder.HasIndex(sb => sb.ExpiresAt);
        builder.HasIndex(sb => sb.ReceivedAt);

        // Kombinierter Index: pro VariantStock nur eine BatchNumber
        builder.HasIndex(sb => new { sb.VariantStockId, sb.BatchNumber })
            .IsUnique();

        // Standardwerte
        builder.Property(sb => sb.Quantity)
            .HasDefaultValue(0);

        builder.Property(sb => sb.ReceivedAt)
            .HasDefaultValueSql("NOW()");

        builder.Property(sb => sb.BatchNumber)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(sb => sb.SupplierBatchNumber)
            .HasMaxLength(200);

        builder.Property(sb => sb.ReceivedFrom)
            .HasMaxLength(200);

        // Beziehung zu VariantStock
        builder.HasOne(sb => sb.VariantStock)
            .WithMany(s => s.Batches)
            .HasForeignKey(sb => sb.VariantStockId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
