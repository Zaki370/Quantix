using Domain.Entities.Classification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Classification;

public class ShippingClassTranslationConfiguration : IEntityTypeConfiguration<ShippingClassTranslation>
{
    public void Configure(EntityTypeBuilder<ShippingClassTranslation> builder)
    {
        builder.ToTable("ShippingClassTranslations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Language)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Description)
            .HasMaxLength(1000);
    }
}
