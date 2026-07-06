using Domain.Entities.Inventory;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Inventory;

public class WarehouseTranslationConfiguration : IEntityTypeConfiguration<WarehouseTranslation>
{
    public void Configure(EntityTypeBuilder<WarehouseTranslation> builder)
    {
        builder.ToTable("WarehouseTranslations");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Language)
            .IsRequired();

        builder.Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(t => t.Description)
            .HasMaxLength(500);

        builder.HasIndex(t => new { t.WarehouseId, t.Language })
            .IsUnique();

        builder.HasOne(t => t.Warehouse)
            .WithMany(w => w.Translations)
            .HasForeignKey(t => t.WarehouseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
