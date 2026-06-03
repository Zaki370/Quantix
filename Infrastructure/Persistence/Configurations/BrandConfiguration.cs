using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class BrandConfiguration : IEntityTypeConfiguration<Brand>
{
    public void Configure(EntityTypeBuilder<Brand> builder)
    {
        builder.ToTable("Brands");
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Logo)
            .HasMaxLength(2048);

        builder.Property(b => b.Slug)
            .HasMaxLength(200);

        builder.HasMany(b => b.Products)
            .WithOne(p => p.Brand)
            .HasForeignKey(p => p.BrandId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(b => b.Translations)
            .WithOne(t => t.Brand)
            .HasForeignKey(t => t.BrandId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
