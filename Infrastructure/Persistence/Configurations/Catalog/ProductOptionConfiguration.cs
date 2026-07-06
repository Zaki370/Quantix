using Domain.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Catalog;

public sealed class ProductOptionConfiguration : IEntityTypeConfiguration<ProductOption>
{
    public void Configure(EntityTypeBuilder<ProductOption> builder)
    {
        builder.ToTable("ProductOptions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedOnAdd();

        // Beziehung zu Product
        builder.HasOne(x => x.Product)
            .WithMany(p => p.Options)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        // Translations
        builder.HasMany(x => x.Translations)
            .WithOne(t => t.ProductOption)
            .HasForeignKey(t => t.ProductOptionId)
            .OnDelete(DeleteBehavior.Cascade);

        // Values
        builder.HasMany(x => x.Values)
            .WithOne(v => v.ProductOption)
            .HasForeignKey(v => v.ProductOptionId)
            .OnDelete(DeleteBehavior.Cascade);

        // Timestamps
        builder.Property(x => x.CreatedAt)
            .HasDefaultValueSql("NOW()");

        builder.Property(x => x.UpdatedAt)
            .IsRequired(false);
    }
}

