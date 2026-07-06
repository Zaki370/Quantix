using Domain.Entities.Stores;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Stores;

public class ProductStoreTranslationConfiguration : IEntityTypeConfiguration<ProductStoreTranslation>
{
    public void Configure(EntityTypeBuilder<ProductStoreTranslation> builder)
    {
        builder.ToTable("ProductStoreTranslations");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Language)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(t => t.MetaTitle)
            .HasMaxLength(300);

        builder.Property(t => t.MetaDescription)
            .HasMaxLength(1000);

        builder.Property(t => t.MetaKeywords)
            .HasMaxLength(500);

        builder.HasIndex(t => new { t.ProductStoreId, t.Language })
            .IsUnique();

        builder.HasOne(t => t.ProductStore)
            .WithMany(ps => ps.Translations)
            .HasForeignKey(t => t.ProductStoreId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
