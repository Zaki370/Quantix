using Domain.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Catalog;

public class ProductVariantImageConfiguration : IEntityTypeConfiguration<ProductVariantImage>
{
    public void Configure(EntityTypeBuilder<ProductVariantImage> builder)
    {
        builder.ToTable("VariantImages");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Url)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.DisplayOrder)
            .HasDefaultValue(0);

        builder.Property(x => x.IsDefault)
            .HasDefaultValue(false);

        builder.HasIndex(x => x.ProductVariantId);
        builder.HasIndex(x => x.IsDefault);

        // Nur ein Default-Bild pro Variant
        builder.HasIndex(x => new { x.ProductVariantId, x.IsDefault })
            .IsUnique()
            .HasFilter("\"IsDefault\" = true");

        builder.HasOne(x => x.ProductVariant)
            .WithMany(v => v.VariantImages)
            .HasForeignKey(x => x.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

