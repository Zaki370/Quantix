using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ProductVariantAttributeOptionConfiguration : IEntityTypeConfiguration<ProductVariantAttributeOption>
{
    public void Configure(EntityTypeBuilder<ProductVariantAttributeOption> builder)
    {
        builder.HasKey(o => o.Id);

        builder.Property(o => o.Name)
            .IsRequired()
            .HasMaxLength(200);
    }
}
