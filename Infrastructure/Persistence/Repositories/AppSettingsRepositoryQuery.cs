using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Entities.Configuration;
using Domain.Enums;
using Infrastructure.Persistence.Context;
using Infrastructure.Persistence.Seed;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class AppSettingsRepositoryQuery
    : GenericRepositoryQuery<AppSetting>, IAppSettingsRepositoryQuery
{
    private readonly IUniversalEncryptionService _encryption;

    public AppSettingsRepositoryQuery(
        ApplicationDbContext context,
        IUniversalEncryptionService encryption)
        : base(context)
    {
        _encryption = encryption;
    }

    public async Task<AppSetting?> GetByKeyAsync(string key, CancellationToken ct = default)
    {
        // 1. DB prüfen
        var res = await _context.AppSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Key == key, ct);

        if (res != null)
        {
            // entschlüsseln
            res.Value = _encryption.DecryptString(res.Value);
            return res;
        }

        // 2. Default suchen
        var defaultSetting = SeedData.DefaultSettings
            .FirstOrDefault(x => x.Key == key);

        if (defaultSetting != null)
        {
            // Default zurückgeben (unverschlüsselt)
            return new AppSetting
            {
                Key = defaultSetting.Key,
                Type = defaultSetting.Type,
                Value = defaultSetting.Value,
                UpdatedAt = DateTime.UtcNow
            };
        }

        // 3. Key existiert nicht und hat keinen Default
        throw new ValidationException(ErrorCode.NO_SETTINGS_FOUND);
    }

    public async Task<bool> ExistsAsync(string key, CancellationToken ct = default)
    {
        return await Query
            .AnyAsync(x => x.Key == key, ct);
    }
}
