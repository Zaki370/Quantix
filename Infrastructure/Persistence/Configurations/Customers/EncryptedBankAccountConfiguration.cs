using Domain.Entities.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Customers;

public class EncryptedBankAccountConfiguration : IEntityTypeConfiguration<EncryptedBankAccount>
{
    public void Configure(EntityTypeBuilder<EncryptedBankAccount> builder)
    {
        builder.ToTable("EncryptedBankAccounts");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.CustomerId)
            .IsRequired();

        builder.HasOne(e => e.Customer)
            .WithMany(c => c.EncryptedBankAccounts)
            .HasForeignKey(e => e.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(e => e.IbanEncrypted)
            .IsRequired();

        builder.Property(e => e.BicEncrypted)
            .IsRequired();

        builder.Property(e => e.AccountHolderEncrypted)
            .IsRequired();

        builder.Property(e => e.BankNameEncrypted)
            .IsRequired();

        builder.Property(e => e.IbanIV)
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(e => e.BicIV)
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(e => e.AccountHolderIV)
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(e => e.BankNameIV)
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(e => e.DisplayName)
            .HasMaxLength(100);

        builder.Property(e => e.IsDefault)
            .IsRequired();
    }
}
