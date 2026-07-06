using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class BrandTranslationConfiguration
    : IEntityTypeConfiguration<BrandTranslation>
{
    public void Configure(EntityTypeBuilder<BrandTranslation> builder)
    {
        builder.ToTable("BrandTranslations");

        builder.HasKey(bt => bt.Id);

        builder.HasIndex(bt => new
        {
            bt.BrandId,
            bt.Language
        })
        .IsUnique();

        builder.Property(bt => bt.Language)
            .IsRequired();

        builder.Property(bt => bt.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(bt => bt.Description)
            .HasMaxLength(4000);

        builder.Property(bt => bt.MetaTitle)
            .HasMaxLength(255);

        builder.Property(bt => bt.MetaDescription)
            .HasMaxLength(500);

        builder.HasOne(bt => bt.Brand)
            .WithMany(b => b.Translations)
            .HasForeignKey(bt => bt.BrandId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}