using Application.Common.Interfaces;
using Domain.Entities.Customers;
using Domain.Entities.Identity;
using Domain.Enums;

namespace Infrastructure.Persistence.Seed;

public static class AdminUserSeeder
{
    public static async Task SeedAsync(IUnitOfWork uow)
    {

        var admin = new User
        {
            Id = Guid.NewGuid(),
            Email = "seed@quantix.com",
            PasswordHash = "$2y$12$50h5lAahNbiN7W.uS/mcq.O2lxarUR.H.OcrmpAJ/2Ff1MYQhA.F2",
            FirstName = "Seed",
            LastName = "Admin",
            Role = UserRole.Admin,
            IsActive = true,
            IsEmailConfirmed = false,
            IsMfaEnabled = false,
            MfaMethod = MfaMethod.None,
            MfaSecretKey = null,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            LastLoginAt = null,
            IsSeed = true,
            RefreshTokens = new List<RefreshToken>(),
            Addresses = new List<Address>(),
            PhoneNumbers = new List<PhoneNumber>()
        };

        await uow.Users.AddAsync(admin);
    }
}
