using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities.Medical;

namespace Infrastructure.Persistence.Configurations.Medical;

public class ProductMedicalIndicationConfiguration : IEntityTypeConfiguration<ProductMedicalIndication>
{
    public void Configure(EntityTypeBuilder<ProductMedicalIndication> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(2000);

        builder.HasIndex(x => x.ProductId);

        builder.HasOne(x => x.Product)
            .WithMany(x => x.MedicalIndications)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}