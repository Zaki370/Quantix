using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class VariantTierPriceConfiguration : IEntityTypeConfiguration<VariantTierPrice>
{
    public void Configure(EntityTypeBuilder<VariantTierPrice> builder)
    {
        builder.ToTable("TierPrices");

        builder.HasKey(tp => tp.Id);

        // Indizes
        builder.HasIndex(tp => tp.ProductVariantId);
        builder.HasIndex(tp => new { tp.ProductVariantId, tp.MinQuantity })
            .IsUnique(); // Pro Variante nur ein TierPrice pro Mindestmenge

        // Decimal Precision
        builder.Property(tp => tp.Price)
            .IsRequired()
            .HasPrecision(18, 2);

        // Mindestmenge
        builder.Property(tp => tp.MinQuantity)
            .IsRequired()
            .HasDefaultValue(1);

        // Aktiv-Flag
        builder.Property(tp => tp.IsActive)
            .IsRequired();

        // Beziehungen
        builder.HasOne(tp => tp.ProductVariant)
            .WithMany(pv => pv.TierPrices)
            .HasForeignKey(tp => tp.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
