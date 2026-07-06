using Domain.Entities.Classification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Classification;

public class MaterialTranslationConfiguration : IEntityTypeConfiguration<MaterialTranslation>
{
    public void Configure(EntityTypeBuilder<MaterialTranslation> builder)
    {
        builder.ToTable("MaterialTranslations");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Language)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(t => t.Description)
            .HasMaxLength(1000);

        builder.HasIndex(t => new { t.MaterialId, t.Language })
            .IsUnique();
    }
}
