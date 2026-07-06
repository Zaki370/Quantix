using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities.Medical;

namespace Infrastructure.Persistence.Configurations.Medical;

public class ProductMedicalDosageFormConfiguration : IEntityTypeConfiguration<ProductMedicalDosageForm>
{
    public void Configure(EntityTypeBuilder<ProductMedicalDosageForm> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Form)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(x => x.ProductVariantId);

        builder.HasIndex(x => new { x.ProductVariantId, x.Form })
            .IsUnique();

        builder.HasOne(x => x.ProductVariant)
            .WithMany(x => x.MedicalDosageForms)
            .HasForeignKey(x => x.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}