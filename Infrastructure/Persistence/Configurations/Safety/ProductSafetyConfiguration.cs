using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities.Safety;

namespace Infrastructure.Persistence.Configurations.Safety;

public class ProductSafetyConfiguration : IEntityTypeConfiguration<ProductSafety>
{
    public void Configure(EntityTypeBuilder<ProductSafety> builder)
    {
        builder.ToTable("ProductSafeties");

        builder.HasKey(ps => ps.Id);

        // Indizes
        builder.HasIndex(ps => ps.ProductId);
        builder.HasIndex(ps => ps.IsHazardous);
        builder.HasIndex(ps => ps.UnNumber);
        builder.HasIndex(ps => ps.RequiresColdChain);

        // Decimal Precision
        builder.Property(ps => ps.StorageTemperatureMin)
            .HasPrecision(18, 2);

        builder.Property(ps => ps.StorageTemperatureMax)
            .HasPrecision(18, 2);

        // Standardwerte
        builder.Property(ps => ps.IsHazardous)
            .HasDefaultValue(false);

        builder.Property(ps => ps.RequiresColdChain)
            .HasDefaultValue(false);

        builder.Property(ps => ps.CreatedAt)
            .HasDefaultValueSql("NOW()");

        // Beziehungen
        builder.HasOne(ps => ps.Product)
            .WithMany(p => p.Safeties)
            .HasForeignKey(ps => ps.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}