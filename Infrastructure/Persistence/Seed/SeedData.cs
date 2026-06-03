using Application.Common.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Seed;

public static class SeedData
{
    public static async Task InitializeAsync(ApplicationDbContext context, IUnitOfWork uow)
    {
        if (!context.Users.Any())
        {
            await SeedSettingsAsync(uow);
            await uow.SaveChangesAsync();

            await SeedRolesAsync(context);
            await context.SaveChangesAsync();

            await SeedRolePermissionsAsync(context);
            await context.SaveChangesAsync();

            await AdminUserSeeder.SeedAsync(uow);
            await uow.SaveChangesAsync();

            await UserRoleAssignmentsSeeder.SeedAsync(context);
            await context.SaveChangesAsync();
        }
        await SeedSettingsAsync(uow);
        await uow.SaveChangesAsync();
    }

    // ---------------------------------------------------------
    // DEFAULT SETTINGS
    // ---------------------------------------------------------
    public static readonly List<AppSetting> DefaultSettings = new()
    {
        new AppSetting
        {
            Key = "app",
            Type = "json",
            Value = """
            {
                "ui": {
                    "theme": "dark"
                },
                "notifications": {
                    "email": { "enabled": true },
                    "push": { "enabled": false },
                    "webhooks": { "url": "" }
                },
                "maintenance": {
                    "enabled": false,
                    "allowedIps": "127.0.0.1, ::1"
                }
            }
            """
        },

        new AppSetting
        {
            Key = "security",
            Type = "json",
            Value = """
            {
                "api": {
                    "tokenRotationDays": 30,
                    "allowedScopes": "read write"
                },
                "rateLimit": {
                    "requestsPerMinute": 70,
                    "loginRequestsPerMinute": 15,
                    "mfaRequestsPerMinute":14,
                    "apiRequestsPerHour": 1111
                },
                "ipBlocking": {
                    "blockedIps": []
                },
                "backup": {
                    "frequency": "daily",
                    "retentionDays": 30
                }
            }
            """
        },

        new AppSetting
        {
            Key = "system",
            Type = "json",
            Value = """
            {
                "shop": {
                    "name": "Quantix"
                },
                "email": {
                    "smtp": {
                        "host": "smtp.example.com",
                        "port": 587,
                        "username": "user@example.com",
                        "password": "Test",
                        "fromName": "Quantix",
                        "fromEmail": "no-reply@quantix.com"
                    }
                },
                "locale": {
                    "timezone": "UTC",
                    "defaultLanguage": "de"
                }
            }
            """
        },

        new AppSetting
        {
            Key = "user",
            Type = "json",
            Value = """
            {
                "passwordPolicy": {
                    "minLength": 8,
                    "requireUppercase": true,
                    "requireNumber": true,
                    "requireSpecial": true
                },
                "session": {
                    "timeoutMinutes": 60,
                    "warningSeconds": 60
                },
                "security": {
                    "require2fa": false
                }
            }
            """
        },

        new AppSetting
        {
            Key = "info",
            Type = "json",
            Value = """
            {
              "impressum": {
                "companyName": "Quantix GmbH",
                "companyStreet": "Musterstraße 1",
                "companyPostalCity": "22307 Hamburg",
                "register": "Amtsgericht Hamburg, HRB 123456",
                "vat": "DE123456789"                
              },
              "contact": {
                "phone": "+49 30 12345678",
                "email": "support@quantix.com",
                "BusinessHours": "Mon-Fri 9am-6pm",
                "ResponseTime": "Within 24 hours"
              }
            }
            """
        }
    };

    // ---------------------------------------------------------
    // SETTINGS SEED
    // ---------------------------------------------------------
    private static async Task SeedSettingsAsync(IUnitOfWork uow)
    {
        foreach (var setting in DefaultSettings)
        {
            await uow.AppSettings.AddSettingsAsync(setting);
        }
    }

    // ---------------------------------------------------------
    // ROLES SEED
    // ---------------------------------------------------------
    private static async Task SeedRolesAsync(ApplicationDbContext context)
    {
        if (context.Roles.Any())
            return;

        var roles = new List<Role>
        {
            new Role { Name = "Admin",        IsSystem = true, Description = "Full system access" },
            new Role { Name = "Cashier",      IsSystem = true, Description = "Point-of-sale operations" },
            new Role { Name = "Finance",      IsSystem = true, Description = "Financial reports and payouts" },
            new Role { Name = "Support",      IsSystem = true, Description = "Customer and order support" },
            new Role { Name = "Warehouse",    IsSystem = true, Description = "Inventory and shipment management" }
        };

        context.Roles.AddRange(roles);
    }

    // ---------------------------------------------------------
    // ROLE PERMISSIONS SEED
    // ---------------------------------------------------------
    private static async Task SeedRolePermissionsAsync(ApplicationDbContext context)
    {
        var seeder = new RolePermissionsSeeder(context);
        await seeder.SeedAsync();
    }
}
