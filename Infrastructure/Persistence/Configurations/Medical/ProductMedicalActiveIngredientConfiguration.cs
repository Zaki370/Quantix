using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities.Medical;

namespace Infrastructure.Persistence.Configurations.Medical;

public class ProductMedicalActiveIngredientConfiguration : IEntityTypeConfiguration<ProductMedicalActiveIngredient>
{
    public void Configure(EntityTypeBuilder<ProductMedicalActiveIngredient> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.Amount)
            .IsRequired()
            .HasPrecision(18, 4);

        builder.Property(x => x.Unit)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(x => x.ProductVariantId);

        builder.HasIndex(x => new { x.ProductVariantId, x.Name });

        builder.HasOne(x => x.ProductVariant)
            .WithMany(x => x.MedicalActiveIngredients)
            .HasForeignKey(x => x.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}