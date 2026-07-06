using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities.Electronic;

namespace Infrastructure.Persistence.Configurations.Electronic;

public class ProductElectronicComponentConfiguration : IEntityTypeConfiguration<ProductElectronicComponent>
{
    public void Configure(EntityTypeBuilder<ProductElectronicComponent> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.ComponentName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.Quantity)
            .IsRequired();

        builder.HasIndex(x => x.ProductVariantId);

        builder.HasOne(x => x.ProductVariant)
            .WithMany(x => x.ElectronicComponents)
            .HasForeignKey(x => x.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}