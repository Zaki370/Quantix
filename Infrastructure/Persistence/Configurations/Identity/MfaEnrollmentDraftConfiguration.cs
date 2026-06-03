using Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Identity;

public class MfaEnrollmentDraftConfiguration
    : IEntityTypeConfiguration<MfaEnrollmentDraft>
{
    public void Configure(
        EntityTypeBuilder<MfaEnrollmentDraft> builder)
    {
        builder.ToTable("MfaEnrollmentDrafts");

        builder.HasKey(x => x.Id);

        // optional -> existing user MFA change
        builder.Property(x => x.UserId)
            .IsRequired(false);

        builder.Property(x => x.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Email)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(x => x.Password)
            .IsRequired();

        builder.Property(x => x.Method)
            .IsRequired();

        builder.Property(x => x.SecretKey)
            .HasMaxLength(500);

        builder.Property(x => x.EmailCode)
            .HasMaxLength(100);

        builder.Property(x => x.IsVerified)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasIndex(x => x.Email);

        builder.HasIndex(x => x.CreatedAt);

        builder.Property(x => x.ExpiresAt)
            .IsRequired();

        builder.HasIndex(x => x.ExpiresAt);
    }
}