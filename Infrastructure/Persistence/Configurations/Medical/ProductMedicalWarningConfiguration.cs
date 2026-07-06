using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities.Medical;

namespace Infrastructure.Persistence.Configurations.Medical;

public class ProductMedicalWarningConfiguration : IEntityTypeConfiguration<ProductMedicalWarning>
{
    public void Configure(EntityTypeBuilder<ProductMedicalWarning> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Warning)
            .IsRequired()
            .HasMaxLength(2000);

        builder.HasIndex(x => x.ProductId);

        builder.HasOne(x => x.Product)
            .WithMany(x => x.MedicalWarnings)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}