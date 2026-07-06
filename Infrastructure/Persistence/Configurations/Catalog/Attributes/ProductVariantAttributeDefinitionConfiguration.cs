using Domain.Entities.Catalog.Attributes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Catalog.Attributes;

public class ProductVariantAttributeDefinitionConfiguration
    : IEntityTypeConfiguration<ProductVariantAttributeDefinition>
{
    public void Configure(EntityTypeBuilder<ProductVariantAttributeDefinition> builder)
    {
        builder.ToTable("VariantAttributeDefinitions");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(a => a.Code)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(a => a.Type)
            .IsRequired();

        builder.HasIndex(a => a.Code).IsUnique();

        // Definition → Options (1:n)
        builder.HasMany(a => a.ProductVariantAttributeOptions)
            .WithOne(o => o.Definition)
            .HasForeignKey(o => o.AttributeDefinitionId)
            .OnDelete(DeleteBehavior.Cascade);

        // Definition → Values (1:n)
        builder.HasMany(a => a.ProductVariantAttributeValues)
            .WithOne(v => v.Definition)
            .HasForeignKey(v => v.AttributeDefinitionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}


