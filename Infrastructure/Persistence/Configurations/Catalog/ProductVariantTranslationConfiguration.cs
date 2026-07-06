using Domain.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Catalog;

public class ProductVariantTranslationConfiguration : IEntityTypeConfiguration<ProductVariantTranslation>
{
    public void Configure(EntityTypeBuilder<ProductVariantTranslation> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Language)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(t => new { t.ProductVariantId, t.Language })
            .IsUnique();

        builder.HasOne(t => t.ProductVariant)
            .WithMany(pv => pv.Translations)
            .HasForeignKey(t => t.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
