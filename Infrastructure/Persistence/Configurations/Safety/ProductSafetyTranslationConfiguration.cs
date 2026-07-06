using Domain.Entities.Safety;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Safety;

public class ProductSafetyTranslationConfiguration : IEntityTypeConfiguration<ProductSafetyTranslation>
{
    public void Configure(EntityTypeBuilder<ProductSafetyTranslation> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Language)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(t => t.Description)
            .HasMaxLength(2000);

        builder.HasIndex(t => new { t.ProductSafetyId, t.Language })
            .IsUnique();

        builder.HasOne(t => t.ProductSafety)
            .WithMany(ps => ps.Translations)
            .HasForeignKey(t => t.ProductSafetyId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
