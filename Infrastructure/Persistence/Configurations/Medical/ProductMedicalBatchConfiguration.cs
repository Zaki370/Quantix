using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities.Medical;

namespace Infrastructure.Persistence.Configurations.Medical;

public class ProductMedicalBatchConfiguration : IEntityTypeConfiguration<ProductMedicalBatch>
{
    public void Configure(EntityTypeBuilder<ProductMedicalBatch> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.BatchNumber)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(x => x.ProductVariantId);

        builder.HasIndex(x => new { x.ProductVariantId, x.BatchNumber })
            .IsUnique();

        builder.HasOne(x => x.ProductVariant)
            .WithMany(x => x.MedicalBatches)
            .HasForeignKey(x => x.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}