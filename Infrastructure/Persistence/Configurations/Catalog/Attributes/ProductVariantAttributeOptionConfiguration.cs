using Domain.Entities.Catalog.Attributes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Catalog.Attributes;

public class ProductVariantAttributeOptionConfiguration
    : IEntityTypeConfiguration<ProductVariantAttributeOption>
{
    public void Configure(EntityTypeBuilder<ProductVariantAttributeOption> builder)
    {
        builder.ToTable("VariantAttributeOptions");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(o => o.AttributeDefinitionId);

        // Option → Definition (n:1)
        builder.HasOne(o => o.Definition)
            .WithMany(d => d.ProductVariantAttributeOptions)
            .HasForeignKey(o => o.AttributeDefinitionId)
            .OnDelete(DeleteBehavior.Cascade);

        // Option → Values (1:n)
        builder.HasMany(o => o.Values)
            .WithOne(v => v.ValueOption)
            .HasForeignKey(v => v.ValueOptionId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
