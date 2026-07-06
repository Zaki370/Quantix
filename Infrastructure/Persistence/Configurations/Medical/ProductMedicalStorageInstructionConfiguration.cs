using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities.Medical;

namespace Infrastructure.Persistence.Configurations.Medical;

public class ProductMedicalStorageInstructionConfiguration : IEntityTypeConfiguration<ProductMedicalStorageInstruction>
{
    public void Configure(EntityTypeBuilder<ProductMedicalStorageInstruction> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Storage)
            .IsRequired()
            .HasMaxLength(2000);

        builder.HasIndex(x => x.ProductId);

        builder.HasOne(x => x.Product)
            .WithMany(x => x.MedicalStorageInstructions)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}