using Domain.Entities.Customers;
using Domain.Enums;

namespace Domain.Entities.Identity;

public class User
{
    public Guid Id { get; set; }

    // Login
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;

    // Klartext nur für Admin/Employee
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public UserRole Role { get; set; } = UserRole.User;

    public bool IsActive { get; set; } = true;
    public bool IsEmailConfirmed { get; set; }
    public bool IsMfaEnabled { get; set; }
    public MfaMethod MfaMethod { get; set; } = MfaMethod.None;
    public string? MfaSecretKey { get; set; }
    public string? MfaEmailCode { get; set; }
    public DateTime? MfaEmailCodeExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool? IsSeed { get; set; }

    // Navigation
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

    // Klartext-Varianten (Admin/Employee)
    public ICollection<Address> Addresses { get; set; } = new List<Address>();
    public ICollection<PhoneNumber> PhoneNumbers { get; set; } = new List<PhoneNumber>();
    public ICollection<RecoveryCode> RecoveryCodes { get; set; } = new List<RecoveryCode>();
    public ICollection<UserRoleAssignment> UserRoles { get; set; } = new List<UserRoleAssignment>();
    public ICollection<UserPermission> UserPermissions { get; set; } = new List<UserPermission>();

}
