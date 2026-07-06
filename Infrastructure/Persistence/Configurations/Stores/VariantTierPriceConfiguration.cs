using Domain.Entities.Stores;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Stores;

public sealed class VariantTierPriceConfiguration : IEntityTypeConfiguration<VariantTierPrice>
{
    public void Configure(EntityTypeBuilder<VariantTierPrice> builder)
    {
        builder.ToTable("TierPrices");

        builder.HasKey(tp => tp.Id);

        builder.HasIndex(tp => tp.ProductVariantId);
        builder.HasIndex(tp => new { tp.ProductVariantId, tp.MinQuantity })
            .IsUnique();

        builder.Property(tp => tp.Price)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(tp => tp.MinQuantity)
            .IsRequired()
            .HasDefaultValue(1);

        builder.Property(tp => tp.IsActive)
            .HasDefaultValue(true);

        builder.HasOne(tp => tp.ProductVariant)
            .WithMany(pv => pv.TierPrices)
            .HasForeignKey(tp => tp.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

