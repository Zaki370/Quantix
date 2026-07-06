using Domain.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Catalog;

public sealed class ProductOptionValueTranslationConfiguration : IEntityTypeConfiguration<ProductOptionValueTranslation>
{
    public void Configure(EntityTypeBuilder<ProductOptionValueTranslation> builder)
    {
        builder.ToTable("ProductOptionValueTranslations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Language)
            .IsRequired();

        builder.Property(x => x.Value)
            .IsRequired()
            .HasMaxLength(255);

        builder.HasIndex(x => new { x.ProductOptionValueId, x.Language })
            .IsUnique();
    }
}

