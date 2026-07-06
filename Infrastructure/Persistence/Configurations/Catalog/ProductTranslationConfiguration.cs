using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Catalog;

public class ProductTranslationConfiguration : IEntityTypeConfiguration<ProductTranslation>
{
    public void Configure(EntityTypeBuilder<ProductTranslation> builder)
    {
        builder.ToTable("ProductTranslations");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Language)
            .IsRequired()
            .HasMaxLength(5);

        builder.Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(t => t.ShortDescription)
            .HasMaxLength(1000);

        builder.Property(t => t.MetaTitle)
            .HasMaxLength(300);

        builder.Property(t => t.MetaDescription)
            .HasMaxLength(1000);

        builder.Property(t => t.MetaKeywords)
            .HasMaxLength(500);

        builder.HasIndex(t => new { t.ProductId, t.Language })
            .IsUnique();

        builder.HasOne(t => t.Product)
            .WithMany(p => p.Translations)
            .HasForeignKey(t => t.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}