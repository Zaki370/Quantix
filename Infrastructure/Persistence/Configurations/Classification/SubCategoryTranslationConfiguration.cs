using Domain.Entities.Classification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Classification;

public class SubCategoryTranslationConfiguration : IEntityTypeConfiguration<SubCategoryTranslation>
{
    public void Configure(EntityTypeBuilder<SubCategoryTranslation> builder)
    {
        builder.ToTable("SubCategoryTranslations");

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
