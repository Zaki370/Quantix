using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities.Sales;

namespace Infrastructure.Persistence.Configurations.Sales;

public class ProductReviewImageConfiguration : IEntityTypeConfiguration<ProductReviewImage>
{
    public void Configure(EntityTypeBuilder<ProductReviewImage> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Url)
            .IsRequired()
            .HasMaxLength(1000);

        builder.HasIndex(x => x.ProductReviewId);

        builder.HasOne(x => x.ProductReview)
            .WithMany(x => x.Images)
            .HasForeignKey(x => x.ProductReviewId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}