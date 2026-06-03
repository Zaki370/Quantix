using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class ProductOptionValueConfiguration : IEntityTypeConfiguration<ProductOptionValue>
{
    public void Configure(EntityTypeBuilder<ProductOptionValue> builder)
    {
        builder.ToTable("ProductOptionValues");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedOnAdd();

        builder.HasMany(x => x.Translations)
            .WithOne(x => x.ProductOptionValue)
            .HasForeignKey(x => x.ProductOptionValueId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(x => x.SortOrder)
            .IsRequired();
    }
}
