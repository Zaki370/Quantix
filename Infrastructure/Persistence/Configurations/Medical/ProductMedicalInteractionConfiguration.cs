using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities.Medical;

namespace Infrastructure.Persistence.Configurations.Medical;

public class ProductMedicalInteractionConfiguration : IEntityTypeConfiguration<ProductMedicalInteraction>
{
    public void Configure(EntityTypeBuilder<ProductMedicalInteraction> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.InteractionWith)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(2000);

        builder.HasIndex(x => x.ProductId);

        builder.HasIndex(x => new { x.ProductId, x.InteractionWith });

        builder.HasOne(x => x.Product)
            .WithMany(x => x.MedicalInteractions)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}