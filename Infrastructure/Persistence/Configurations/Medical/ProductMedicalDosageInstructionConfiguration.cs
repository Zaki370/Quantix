using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities.Medical;

namespace Infrastructure.Persistence.Configurations.Medical;

public class ProductMedicalDosageInstructionConfiguration : IEntityTypeConfiguration<ProductMedicalDosageInstruction>
{
    public void Configure(EntityTypeBuilder<ProductMedicalDosageInstruction> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Instruction)
            .IsRequired()
            .HasMaxLength(2000);

        builder.HasIndex(x => x.ProductVariantId);

        builder.HasOne(x => x.ProductVariant)
            .WithMany(x => x.MedicalDosageInstructions)
            .HasForeignKey(x => x.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}