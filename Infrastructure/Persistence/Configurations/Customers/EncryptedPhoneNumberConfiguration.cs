using Domain.Entities.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Customers;

public class EncryptedPhoneNumberConfiguration : IEntityTypeConfiguration<EncryptedPhoneNumber>
{
    public void Configure(EntityTypeBuilder<EncryptedPhoneNumber> builder)
    {
        builder.ToTable("EncryptedPhoneNumbers");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.CustomerId)
            .IsRequired();

        builder.HasOne(e => e.Customer)
            .WithMany(c => c.EncryptedPhoneNumbers)
            .HasForeignKey(e => e.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(e => e.CipherText)
            .IsRequired();

        builder.Property(e => e.IV)
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(e => e.Type)
            .IsRequired();

        builder.Property(e => e.Label)
            .HasMaxLength(100);
    }
}
