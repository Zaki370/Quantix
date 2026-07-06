using Domain.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Catalog;

public class ProductImageTranslationConfiguration : IEntityTypeConfiguration<ProductImageTranslation>
{
    public void Configure(EntityTypeBuilder<ProductImageTranslation> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Language)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(t => t.AltText)
            .HasMaxLength(500);

        builder.HasIndex(t => new { t.ProductImageId, t.Language })
            .IsUnique();

        builder.HasOne(t => t.ProductImage)
            .WithMany(pi => pi.Translations)
            .HasForeignKey(t => t.ProductImageId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
