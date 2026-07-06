using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities.Catalog;
using Domain.Entities.Electronic;

namespace Infrastructure.Persistence.Configurations.Electronic;

public class ProductElectronicCompatibilityConfiguration : IEntityTypeConfiguration<ProductElectronicCompatibility>
{
    public void Configure(EntityTypeBuilder<ProductElectronicCompatibility> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompatibleWith)
            .IsRequired()
            .HasMaxLength(500);

        builder.HasIndex(x => x.ProductId);

        builder.HasOne<Product>()
            .WithMany()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}