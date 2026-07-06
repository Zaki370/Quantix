using Domain.Entities.Classification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Classification;

public class ShippingClassConfiguration : IEntityTypeConfiguration<ShippingClass>
{
    public void Configure(EntityTypeBuilder<ShippingClass> builder)
    {
        builder.ToTable("ShippingClasses");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.BaseRate)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.UpdatedAt);

        builder
            .HasMany(x => x.Translations)
            .WithOne(t => t.ShippingClass)
            .HasForeignKey(t => t.ShippingClassId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}