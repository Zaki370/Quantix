using Domain.Entities.Catalog.Attributes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Catalog.Attributes;

public class ProductVariantAttributeValueConfiguration : IEntityTypeConfiguration<ProductVariantAttributeValue>
{
    public void Configure(EntityTypeBuilder<ProductVariantAttributeValue> builder)
    {
        builder.ToTable("VariantAttributeValues");

        builder.HasKey(v => v.Id);

        builder.Property(v => v.ValueText)
            .HasMaxLength(500);

        builder.Property(v => v.ValueNumber)
            .HasPrecision(18, 2);

        builder.Property(v => v.ValueBoolean);

        builder.HasIndex(v => v.ProductVariantId);
        builder.HasIndex(v => v.AttributeDefinitionId);
        builder.HasIndex(v => v.ValueOptionId);

        // Definition (1:n)
        builder.HasOne(v => v.Definition)
            .WithMany(d => d.ProductVariantAttributeValues)
            .HasForeignKey(v => v.AttributeDefinitionId)
            .OnDelete(DeleteBehavior.Cascade);

        // Option (1:n)
        builder.HasOne(v => v.ValueOption)
            .WithMany(o => o.Values)
            .HasForeignKey(v => v.ValueOptionId)
            .OnDelete(DeleteBehavior.SetNull);

        // Variant (1:n)
        builder.HasOne(v => v.ProductVariant)
            .WithMany(pv => pv.Attributes)
            .HasForeignKey(v => v.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}


