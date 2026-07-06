using Domain.Entities.Classification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Classification;

public class TaxClassTranslationConfiguration : IEntityTypeConfiguration<TaxClassTranslation>
{
    public void Configure(EntityTypeBuilder<TaxClassTranslation> builder)
    {
        builder.ToTable("TaxClassTranslations");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Language)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(t => t.Description)
            .HasMaxLength(1000);

        builder.HasIndex(t => new { t.TaxClassId, t.Language })
            .IsUnique();
    }
}
