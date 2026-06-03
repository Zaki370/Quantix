using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities;

namespace Infrastructure.Persistence.Configurations;

public class StockBatchConfiguration : IEntityTypeConfiguration<StockBatch>
{
    public void Configure(EntityTypeBuilder<StockBatch> builder)
    {
        builder.ToTable("StockBatches");

        builder.HasKey(sb => sb.Id);

        // Indizes
        builder.HasIndex(sb => sb.StockId);
        builder.HasIndex(sb => sb.BatchNumber);
        builder.HasIndex(sb => sb.ExpiresAt);
        builder.HasIndex(sb => sb.ReceivedAt);

        // Kombinierter Index für Batch-Suche
        builder.HasIndex(sb => new { sb.StockId, sb.BatchNumber })
            .IsUnique();

        // Standardwerte
        builder.Property(sb => sb.Quantity)
            .HasDefaultValue(0);

        builder.Property(sb => sb.ReceivedAt)
            .HasDefaultValueSql("NOW()");

        // Beziehung zu Stock (wir erstellen Stock gleich)
        builder.HasOne(sb => sb.Stock)
            .WithMany(s => s.Batches)
            .HasForeignKey(sb => sb.StockId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}