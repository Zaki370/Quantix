using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities.Industrial;

namespace Infrastructure.Persistence.Configurations.Industrial;

public class ProductIndustrialCertificateConfiguration : IEntityTypeConfiguration<ProductIndustrialCertificate>
{
    public void Configure(EntityTypeBuilder<ProductIndustrialCertificate> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.CertificateType)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(x => x.FileUrl)
            .IsRequired()
            .HasMaxLength(1000);

        builder.HasIndex(x => x.ProductId);

        builder.HasOne(x => x.Product)
            .WithMany(x => x.IndustrialCertificates)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}