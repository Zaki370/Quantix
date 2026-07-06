using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities.Classification;

public class MaterialConfiguration : IEntityTypeConfiguration<Material>
{
    public void Configure(EntityTypeBuilder<Material> builder)
    {
        builder.ToTable("Materials");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.CareInstructions)
            .HasMaxLength(2000);

        builder.Property(m => m.IsActive)
            .HasDefaultValue(true);

        builder.HasMany(m => m.Translations)
            .WithOne(t => t.Material)
            .HasForeignKey(t => t.MaterialId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
