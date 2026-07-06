using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities.Catalog;

namespace Infrastructure.Persistence.Configurations.Catalog;

public class ProductImageConfiguration : IEntityTypeConfiguration<ProductVariantImage>
{
    public void Configure(EntityTypeBuilder<ProductVariantImage> builder)
    {
        builder.ToTable("ProductImages");

        builder.HasKey(pi => pi.Id);

        // Indizes
        builder.HasIndex(pi => pi.ProductVariantId);
        builder.HasIndex(pi => pi.DisplayOrder);
        builder.HasIndex(pi => pi.IsDefault);

        // Nur ein Default-Bild pro Variant
        builder.HasIndex(pi => new { pi.ProductVariantId, pi.IsDefault })
            .IsUnique()
            .HasFilter("\"IsDefault\" = true");

        // Standardwerte
        builder.Property(pi => pi.DisplayOrder)
            .HasDefaultValue(0);

        builder.Property(pi => pi.IsDefault)
            .HasDefaultValue(false);

        // Beziehung zu ProductVariant
        builder.HasOne(pi => pi.ProductVariant)
            .WithMany(v => v.VariantImages)
            .HasForeignKey(pi => pi.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
