using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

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

        builder.HasMany(t => t.Products)
            .WithOne(p => p.TaxClass)
            .HasForeignKey(p => p.TaxClassId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(t => t.Translations)
            .WithOne(tr => tr.TaxClass)
            .HasForeignKey(tr => tr.TaxClassId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}