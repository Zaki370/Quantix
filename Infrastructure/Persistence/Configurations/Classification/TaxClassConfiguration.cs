using Domain.Entities.Classification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Classification;

public class TaxClassConfiguration : IEntityTypeConfiguration<TaxClass>
{
    public void Configure(EntityTypeBuilder<TaxClass> builder)
    {
        builder.ToTable("TaxClasses");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Rate)
            .IsRequired();

        builder.Property(t => t.IsDefault)
            .HasDefaultValue(false);

        builder.Property(t => t.IsActive)
            .HasDefaultValue(true);

        builder.Property(t => t.CreatedAt)
            .HasDefaultValueSql("NOW()");

        // Beziehung zu ProductVariant
        builder.HasMany(t => t.ProductVariants)
            .WithOne(v => v.TaxClass)
            .HasForeignKey(v => v.TaxClassId)
            .OnDelete(DeleteBehavior.Restrict);

        // Translations
        builder.HasMany(t => t.Translations)
            .WithOne(tr => tr.TaxClass)
            .HasForeignKey(tr => tr.TaxClassId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
