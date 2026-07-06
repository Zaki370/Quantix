using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class CategoryTranslationConfiguration
    : IEntityTypeConfiguration<CategoryTranslation>
{
    public void Configure(EntityTypeBuilder<CategoryTranslation> builder)
    {
        builder.ToTable("CategoryTranslations");

        builder.HasKey(ct => ct.Id);

        builder.HasIndex(ct => new
        {
            ct.CategoryId,
            ct.Language
        }).IsUnique();

        builder.Property(ct => ct.Language)
            .IsRequired();

        builder.Property(ct => ct.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(ct => ct.Description)
            .HasMaxLength(4000);

        builder.Property(ct => ct.MetaTitle)
            .HasMaxLength(255);

        builder.Property(ct => ct.MetaDescription)
            .HasMaxLength(500);

        builder.HasOne(ct => ct.Category)
            .WithMany(c => c.Translations)
            .HasForeignKey(ct => ct.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}