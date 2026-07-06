using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities.Medical;

namespace Infrastructure.Persistence.Configurations.Medical;

public class ProductMedicalApprovalConfiguration : IEntityTypeConfiguration<ProductMedicalApproval>
{
    public void Configure(EntityTypeBuilder<ProductMedicalApproval> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Authority)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.ApprovalNumber)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(x => x.ProductId);

        builder.HasIndex(x => new { x.ProductId, x.Authority, x.ApprovalNumber })
            .IsUnique();

        builder.HasOne(x => x.Product)
            .WithMany(x => x.MedicalApprovals)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}