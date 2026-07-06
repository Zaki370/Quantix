using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities.Electronic;

namespace Infrastructure.Persistence.Configurations.Electronic;

public class ProductElectronicSpecificationGroupConfiguration : IEntityTypeConfiguration<ProductElectronicSpecificationGroup>
{
    public void Configure(EntityTypeBuilder<ProductElectronicSpecificationGroup> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(x => x.Name);

        builder.HasMany(x => x.Specifications)
            .WithOne(x => x.ProductElectronicSpecificationGroup)
            .HasForeignKey(x => x.ProductElectronicSpecificationGroupId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}