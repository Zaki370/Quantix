using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities.Catalog;

namespace Infrastructure.Persistence.Configurations.Catalog;

public class ProductSeoConfiguration : IEntityTypeConfiguration<ProductSeo>
{
    public void Configure(EntityTypeBuilder<ProductSeo> builder)
    {
        builder.ToTable("ProductSeos");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.MetaTitle)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.MetaDescription)
            .IsRequired()
            .HasMaxLength(1000);

        builder.HasIndex(x => x.ProductId)
            .IsUnique();

        builder.HasOne(x => x.Product)
            .WithOne(x => x.ProductSeo)
            .HasForeignKey<ProductSeo>(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}