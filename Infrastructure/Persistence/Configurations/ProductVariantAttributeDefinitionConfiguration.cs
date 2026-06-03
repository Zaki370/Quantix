using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ProductVariantAttributeDefinitionConfiguration : IEntityTypeConfiguration<ProductVariantAttributeDefinition>
{
    public void Configure(EntityTypeBuilder<ProductVariantAttributeDefinition> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(a => a.Code)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(a => a.Type)
            .IsRequired();

        builder.HasMany(a => a.Options)
            .WithOne(o => o.AttributeDefinition)
            .HasForeignKey(o => o.AttributeDefinitionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
