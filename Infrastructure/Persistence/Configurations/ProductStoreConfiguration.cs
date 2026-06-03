using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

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

        builder.HasIndex(ps => new { ps.ProductId, ps.StoreId })
            .IsUnique();

        builder.HasIndex(ps => new { ps.StoreId, ps.Slug })
            .IsUnique();

        builder.HasOne(ps => ps.Product)
            .WithMany(p => p.ProductStores)
            .HasForeignKey(ps => ps.ProductId)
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
