using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities.Medical;

namespace Infrastructure.Persistence.Configurations.Medical;

public class ProductMedicalStrengthConfiguration : IEntityTypeConfiguration<ProductMedicalStrength>
{
    public void Configure(EntityTypeBuilder<ProductMedicalStrength> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Strength)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(x => x.ProductVariantId);

        builder.HasIndex(x => new { x.ProductVariantId, x.Strength })
            .IsUnique();

        builder.HasOne(x => x.ProductVariant)
            .WithMany(x => x.MedicalStrengths)
            .HasForeignKey(x => x.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}