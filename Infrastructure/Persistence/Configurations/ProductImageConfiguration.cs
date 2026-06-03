using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities;

namespace Infrastructure.Persistence.Configurations;

public class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
{
    public void Configure(EntityTypeBuilder<ProductImage> builder)
    {
        builder.ToTable("ProductImages");

        builder.HasKey(pi => pi.Id);

        // Indizes
        builder.HasIndex(pi => pi.ProductId);
        builder.HasIndex(pi => pi.DisplayOrder);
        builder.HasIndex(pi => pi.IsDefault);

        // Kombinierter Index: Pro Product nur ein Main Image
        builder.HasIndex(pi => new { pi.ProductId, pi.IsDefault })
            .IsUnique()
            .HasFilter("\"IsDefault\" = true");  // PostgreSQL Filter für Unique Constraint

        // Standardwerte
        builder.Property(pi => pi.DisplayOrder)
            .HasDefaultValue(0);

        builder.Property(pi => pi.IsDefault)
            .HasDefaultValue(false);        

        // Beziehungen
        builder.HasOne(pi => pi.Product)
            .WithMany(p => p.Images)
            .HasForeignKey(pi => pi.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}