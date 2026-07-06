using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities.Industrial;

namespace Infrastructure.Persistence.Configurations.Industrial;

public class ProductIndustrialBillOfMaterialsConfiguration : IEntityTypeConfiguration<ProductIndustrialBillOfMaterials>
{
    public void Configure(EntityTypeBuilder<ProductIndustrialBillOfMaterials> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(2000);

        builder.HasIndex(x => x.ProductVariantId);

        builder.HasOne(x => x.ProductVariant)
            .WithMany(x => x.BillOfMaterials)
            .HasForeignKey(x => x.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}