using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities.Catalog;

namespace Infrastructure.Persistence.Configurations.Catalog;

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

        // FK-Indizes
        builder.HasIndex(pv => pv.ColorId);
        builder.HasIndex(pv => pv.SizeId);
        builder.HasIndex(pv => pv.MaterialId);
        builder.HasIndex(pv => pv.UnitId);
        builder.HasIndex(pv => pv.UnitOfMeasureId);
        builder.HasIndex(pv => pv.ShippingClassId);
        builder.HasIndex(pv => pv.TaxClassId);

        // Decimal Precision
        builder.Property(pv => pv.Price).HasPrecision(18, 2);
        builder.Property(pv => pv.CompareAtPrice).HasPrecision(18, 2);
        builder.Property(pv => pv.CostPrice).HasPrecision(18, 2);

        builder.Property(pv => pv.Weight).HasPrecision(18, 3);
        builder.Property(pv => pv.Length).HasPrecision(18, 2);
        builder.Property(pv => pv.Width).HasPrecision(18, 2);
        builder.Property(pv => pv.Height).HasPrecision(18, 2);

        // Standardwerte
        builder.Property(pv => pv.IsActive).HasDefaultValue(true);
        builder.Property(pv => pv.IsDefault).HasDefaultValue(false);
        builder.Property(pv => pv.CreatedAt).HasDefaultValueSql("NOW()");

        // Beziehungen
        builder.HasOne(pv => pv.Product)
            .WithMany(p => p.Variants)
            .HasForeignKey(pv => pv.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(pv => pv.Color)
            .WithMany(c => c.ProductVariants)
            .HasForeignKey(pv => pv.ColorId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(pv => pv.Size)
            .WithMany(s => s.ProductVariants)
            .HasForeignKey(pv => pv.SizeId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(pv => pv.Material)
            .WithMany(m => m.ProductVariants)
            .HasForeignKey(pv => pv.MaterialId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(pv => pv.Unit)
            .WithMany(u => u.ProductVariants)
            .HasForeignKey(pv => pv.UnitId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(pv => pv.UnitOfMeasure)
            .WithMany()
            .HasForeignKey(pv => pv.UnitOfMeasureId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(pv => pv.ShippingClass)
            .WithMany(sc => sc.ProductVariants)
            .HasForeignKey(pv => pv.ShippingClassId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(pv => pv.TaxClass)
            .WithMany(tc => tc.ProductVariants)
            .HasForeignKey(pv => pv.TaxClassId)
            .OnDelete(DeleteBehavior.Restrict);

        // Barcode
        builder.HasIndex(pv => pv.Barcode);
        builder.HasIndex(pv => pv.Mpn);

        builder.Property(pv => pv.Barcode).HasMaxLength(50);
        builder.Property(pv => pv.BarcodeType).HasMaxLength(20);
        builder.Property(pv => pv.BarcodeImageUrl).HasMaxLength(500);

        // Collections
        builder.HasMany(v => v.StorePrices)
            .WithOne(sp => sp.ProductVariant)
            .HasForeignKey(sp => sp.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(v => v.Attributes)
            .WithOne(a => a.ProductVariant)
            .HasForeignKey(a => a.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(v => v.VariantImages)
            .WithOne(i => i.ProductVariant)
            .HasForeignKey(i => i.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(v => v.Translations)
            .WithOne(t => t.ProductVariant)
            .HasForeignKey(t => t.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(v => v.ProductStores)
            .WithOne(ps => ps.ProductVariant)
            .HasForeignKey(ps => ps.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);

        // Electronic Components
        builder.HasMany(v => v.ElectronicComponents)
            .WithOne(x => x.ProductVariant)
            .HasForeignKey(x => x.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);

        // Electronic Specifications
        builder.HasMany(v => v.ElectronicSpecifications)
            .WithOne(x => x.ProductVariant)
            .HasForeignKey(x => x.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);

        // Industrial BOM
        builder.HasMany(v => v.BillOfMaterials)
            .WithOne(x => x.ProductVariant)
            .HasForeignKey(x => x.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);

        // Medical - Active Ingredients
        builder.HasMany(v => v.MedicalActiveIngredients)
            .WithOne(x => x.ProductVariant)
            .HasForeignKey(x => x.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);

        // Medical - Batches
        builder.HasMany(v => v.MedicalBatches)
            .WithOne(x => x.ProductVariant)
            .HasForeignKey(x => x.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);

        // Medical - Dosage Forms
        builder.HasMany(v => v.MedicalDosageForms)
            .WithOne(x => x.ProductVariant)
            .HasForeignKey(x => x.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);

        // Medical - Dosage Instructions
        builder.HasMany(v => v.MedicalDosageInstructions)
            .WithOne(x => x.ProductVariant)
            .HasForeignKey(x => x.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);

        // Medical - Expiry
        builder.HasMany(v => v.MedicalExpiries)
            .WithOne(x => x.ProductVariant)
            .HasForeignKey(x => x.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);

        // Medical - Strength
        builder.HasMany(v => v.MedicalStrengths)
            .WithOne(x => x.ProductVariant)
            .HasForeignKey(x => x.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);

    }
}
