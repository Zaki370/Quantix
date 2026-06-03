using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(p => p.Id);

        // Indizes
        builder.HasIndex(p => p.Slug).IsUnique();
        builder.HasIndex(p => p.CategoryId);
        builder.HasIndex(p => p.SubCategoryId);
        builder.HasIndex(p => p.IsActive);
        builder.HasIndex(p => p.IsNew);
        builder.HasIndex(p => p.IsBestseller);

        // JSON-Spalten
        builder.Property(p => p.GalleryImageUrls).HasColumnType("jsonb");
        builder.Property(p => p.VideoUrls).HasColumnType("jsonb");

        // Standardwerte
        builder.Property(p => p.VatRate).HasDefaultValue(19);
        builder.Property(p => p.IsActive).HasDefaultValue(true);
        builder.Property(p => p.IsNew).HasDefaultValue(false);
        builder.Property(p => p.IsBestseller).HasDefaultValue(false);
        builder.Property(p => p.CreatedAt).HasDefaultValueSql("NOW()");

        // Category
        builder.HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // SubCategory
        builder.HasOne(p => p.SubCategory)
            .WithMany(sc => sc.Products)
            .HasForeignKey(p => p.SubCategoryId)
            .OnDelete(DeleteBehavior.SetNull);

        // ProductStores
        builder.HasMany(p => p.ProductStores)
            .WithOne(ps => ps.Product)
            .HasForeignKey(ps => ps.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        // Translations
        builder.HasMany(p => p.Translations)
            .WithOne(t => t.Product)
            .HasForeignKey(t => t.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        // Variants (FEHLTE!)
        builder.HasMany(p => p.Variants)
            .WithOne(v => v.Product)
            .HasForeignKey(v => v.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

