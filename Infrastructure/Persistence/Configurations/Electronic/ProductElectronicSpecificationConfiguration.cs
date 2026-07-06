using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities.Electronic;

namespace Infrastructure.Persistence.Configurations.Electronic;

public class ProductElectronicSpecificationConfiguration : IEntityTypeConfiguration<ProductElectronicSpecification>
{
    public void Configure(EntityTypeBuilder<ProductElectronicSpecification> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Key)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Value)
            .IsRequired()
            .HasMaxLength(1000);

        builder.HasIndex(x => x.ProductVariantId);

        builder.HasIndex(x => new { x.ProductVariantId, x.Key });

        builder.HasOne(x => x.ProductVariant)
            .WithMany(x => x.ElectronicSpecifications)
            .HasForeignKey(x => x.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.ProductElectronicSpecificationGroup)
            .WithMany(x => x.Specifications)
            .HasForeignKey(x => x.ProductElectronicSpecificationGroupId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}