using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class VariantStorePriceConfiguration : IEntityTypeConfiguration<VariantStorePrice>
{
    public void Configure(EntityTypeBuilder<VariantStorePrice> builder)
    {
        builder.ToTable("StorePrices");

        builder.HasKey(sp => sp.Id);

        // Indizes
        builder.HasIndex(sp => sp.ProductVariantId);
        builder.HasIndex(sp => sp.StoreId);

        // Pro Variante & Store darf es nur einen Preis geben
        builder.HasIndex(sp => new { sp.ProductVariantId, sp.StoreId })
            .IsUnique();

        // Decimal Precision
        builder.Property(sp => sp.Price)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(sp => sp.CompareAtPrice)
            .HasPrecision(18, 2);

        builder.Property(sp => sp.CostPrice)
            .HasPrecision(18, 2);

        // Aktiv-Flag
        builder.Property(sp => sp.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        // Beziehungen
        builder.HasOne(sp => sp.ProductVariant)
            .WithMany(pv => pv.StorePrices)
            .HasForeignKey(sp => sp.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(sp => sp.Store)
            .WithMany(s => s.VariantStorePrices)
            .HasForeignKey(sp => sp.StoreId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
