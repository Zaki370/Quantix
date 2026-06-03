using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities;

namespace Infrastructure.Persistence.Configurations;

public class ProductVariantConfiguration : IEntityTypeConfiguration<ProductVariant>
{
    public void Configure(EntityTypeBuilder<ProductVariant> builder)
    {
        builder.ToTable("ProductVariants");

        builder.HasKey(pv => pv.Id);

        // Indizes
        builder.HasIndex(pv => pv.Sku).IsUnique();
        builder.HasIndex(pv => pv.Gtin);
        builder.HasIndex(pv => pv.ProductId);
        builder.HasIndex(pv => pv.IsActive);
        builder.HasIndex(pv => pv.IsDefault);

        // Indizes für Fremdschlüssel
        builder.HasIndex(pv => pv.ColorId);
        builder.HasIndex(pv => pv.SizeId);
        builder.HasIndex(pv => pv.MaterialId);
        builder.HasIndex(pv => pv.UnitId);
        builder.HasIndex(pv => pv.UnitOfMeasureId);

        // Decimal Precision
        builder.Property(pv => pv.Price)
            .HasPrecision(18, 2);

        builder.Property(pv => pv.CompareAtPrice)
            .HasPrecision(18, 2);

        builder.Property(pv => pv.CostPrice)
            .HasPrecision(18, 2);

        builder.Property(pv => pv.Margin)
            .HasPrecision(18, 2);

        // Versandmaße (mm, Gramm)
        builder.Property(pv => pv.Weight)
            .HasPrecision(18, 3);

        builder.Property(pv => pv.Length)
            .HasPrecision(18, 2);

        builder.Property(pv => pv.Width)
            .HasPrecision(18, 2);

        builder.Property(pv => pv.Height)
            .HasPrecision(18, 2);

        builder.Property(pv => pv.Volume)
            .HasPrecision(18, 2);

        // Standardwerte
        builder.Property(pv => pv.IsActive)
            .HasDefaultValue(true);

        builder.Property(pv => pv.IsDefault)
            .HasDefaultValue(false);

        builder.Property(pv => pv.CreatedAt)
            .HasDefaultValueSql("NOW()");

        // Beziehungen
        builder.HasOne(pv => pv.Product)
            .WithMany(p => p.Variants)
            .HasForeignKey(pv => pv.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        // Beziehung zu Color
        builder.HasOne(pv => pv.Color)
            .WithMany(c => c.ProductVariants)
            .HasForeignKey(pv => pv.ColorId)
            .OnDelete(DeleteBehavior.SetNull);

        // Beziehung zu Size
        builder.HasOne(pv => pv.Size)
            .WithMany(s => s.ProductVariants)
            .HasForeignKey(pv => pv.SizeId)
            .OnDelete(DeleteBehavior.SetNull);

        // Beziehung zu Material
        builder.HasOne(pv => pv.Material)
            .WithMany(m => m.ProductVariants)
            .HasForeignKey(pv => pv.MaterialId)
            .OnDelete(DeleteBehavior.SetNull);

        // Beziehung zu Unit (Gewicht/Volumen)
        builder.HasOne(pv => pv.Unit)
            .WithMany(u => u.ProductVariants)
            .HasForeignKey(pv => pv.UnitId)
            .OnDelete(DeleteBehavior.SetNull);

        // Beziehung zu UnitOfMeasure (Verkaufseinheit)
        builder.HasOne(pv => pv.UnitOfMeasure)
            .WithMany()
            .HasForeignKey(pv => pv.UnitOfMeasureId)
            .OnDelete(DeleteBehavior.SetNull);

        // Indizes für Barcode
        builder.HasIndex(pv => pv.Barcode);
        builder.HasIndex(pv => pv.Gtin);
        builder.HasIndex(pv => pv.Mpn);

        // Barcode Konfiguration
        builder.Property(pv => pv.Barcode)
            .HasMaxLength(50);

        builder.Property(pv => pv.BarcodeType)
            .HasMaxLength(20);

        builder.Property(pv => pv.BarcodeImageUrl)
            .HasMaxLength(500);

        builder.HasMany(v => v.StorePrices)
            .WithOne(sp => sp.ProductVariant)
            .HasForeignKey(sp => sp.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(v => v.Attributes)
            .WithOne(a => a.ProductVariant)
            .HasForeignKey(a => a.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}