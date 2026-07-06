using Domain.Entities.Classification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Classification;

public class UnitTranslationConfiguration : IEntityTypeConfiguration<UnitTranslation>
{
    public void Configure(EntityTypeBuilder<UnitTranslation> builder)
    {
        builder.ToTable("UnitTranslations");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Language)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(t => new { t.UnitId, t.Language })
            .IsUnique();
    }
}
