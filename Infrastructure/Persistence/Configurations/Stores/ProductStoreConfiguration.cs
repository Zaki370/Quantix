using Domain.Entities.Stores;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Stores;

public class ProductStoreConfiguration : IEntityTypeConfiguration<ProductStore>
{
    public void Configure(EntityTypeBuilder<ProductStore> builder)
    {
        builder.ToTable("ProductStores");

        builder.HasKey(ps => ps.Id);

        builder.Property(ps => ps.Slug)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(ps => ps.IsActive)
            .HasDefaultValue(true);

        builder.HasIndex(ps => new { ps.ProductVariantId, ps.StoreId })
            .IsUnique();

        builder.HasIndex(ps => new { ps.StoreId, ps.Slug })
            .IsUnique();

        builder.HasOne(ps => ps.ProductVariant)
            .WithMany(v => v.ProductStores)
            .HasForeignKey(ps => ps.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ps => ps.Store)
            .WithMany(s => s.ProductStores)
            .HasForeignKey(ps => ps.StoreId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(ps => ps.Translations)
            .WithOne(t => t.ProductStore)
            .HasForeignKey(t => t.ProductStoreId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

