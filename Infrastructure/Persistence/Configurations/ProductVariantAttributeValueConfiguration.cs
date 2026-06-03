using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ProductVariantAttributeValueConfiguration : IEntityTypeConfiguration<ProductVariantAttributeValue>
{
    public void Configure(EntityTypeBuilder<ProductVariantAttributeValue> builder)
    {
        builder.HasKey(v => v.Id);

        builder.Property(v => v.ValueText).HasMaxLength(500);

        builder.Property(v => v.ValueNumber);
        builder.Property(v => v.ValueBoolean);

        builder.HasOne(v => v.Definition)
            .WithMany()
            .HasForeignKey(v => v.AttributeDefinitionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ProductVariantAttributeOption>()
            .WithMany()
            .HasForeignKey(v => v.ValueOptionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
