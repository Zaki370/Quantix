using Domain.Entities.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Customers;

public class EncryptedAddressConfiguration : IEntityTypeConfiguration<EncryptedAddress>
{
    public void Configure(EntityTypeBuilder<EncryptedAddress> builder)
    {
        builder.ToTable("EncryptedAddresses");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.CustomerId)
            .IsRequired();

        builder.HasOne(e => e.Customer)
            .WithMany(c => c.EncryptedAddresses)
            .HasForeignKey(e => e.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(e => e.CipherText)
            .IsRequired();

        builder.Property(e => e.IV)
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(e => e.IsDefault)
            .IsRequired();

        builder.Property(e => e.IsActive)
            .IsRequired();

        builder.Property(e => e.CreatedAt)
            .IsRequired();

        builder.Property(e => e.UpdatedAt)
            .IsRequired(false);
    }
}
