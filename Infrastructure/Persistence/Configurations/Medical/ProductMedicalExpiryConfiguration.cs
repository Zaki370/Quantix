using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities.Medical;

namespace Infrastructure.Persistence.Configurations.Medical;

public class ProductMedicalExpiryConfiguration : IEntityTypeConfiguration<ProductMedicalExpiry>
{
    public void Configure(EntityTypeBuilder<ProductMedicalExpiry> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.ExpiryDate)
            .IsRequired();

        builder.HasIndex(x => x.ProductVariantId);

        builder.HasIndex(x => new { x.ProductVariantId, x.ExpiryDate });

        builder.HasOne(x => x.ProductVariant)
            .WithMany(x => x.MedicalExpiries)
            .HasForeignKey(x => x.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}