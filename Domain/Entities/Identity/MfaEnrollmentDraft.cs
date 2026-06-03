using Domain.Enums;

namespace Domain.Entities.Identity;

public class MfaEnrollmentDraft
{
    public Guid Id { get; set; }

    // optional UserId to link the draft to an existing user, but can be null for new users
    public Guid? UserId { get; set; }

    // Draft User Data
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Password { get; set; } = default!;

    // MFA
    public MfaMethod Method { get; set; } // 1 = Authenticator, 2 = Email

    public string? SecretKey { get; set; }
    public string? EmailCode { get; set; }
    public DateTime? EmailCodeExpiresAt { get; set; }

    public bool IsVerified { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime ExpiresAt { get; set; } = DateTime.UtcNow.AddMinutes(10);
}