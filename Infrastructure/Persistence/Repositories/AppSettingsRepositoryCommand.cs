using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Entities.Configuration;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class AppSettingsRepositoryCommand
    : GenericRepositoryCommand<AppSetting>, IAppSettingsRepositoryCommand
{
    private readonly IUniversalEncryptionService _encryption;

    public AppSettingsRepositoryCommand(
        ApplicationDbContext context,
        IUniversalEncryptionService encryption)
        : base(context)
    {
        _encryption = encryption;
    }

    // Direkte Basis-Methoden sperren – immer nur über AddSettingsAsync/UpdateSettingsAsync gehen
    public override Task AddAsync(AppSetting entity, CancellationToken cancellationToken = default)
        => throw new InvalidOperationException("Verwende AddSettingsAsync um Verschlüsselung sicherzustellen.");

    public override Task AddRangeAsync(IEnumerable<AppSetting> entities, CancellationToken cancellationToken = default)
        => throw new InvalidOperationException("Verwende AddSettingsAsync um Verschlüsselung sicherzustellen.");

    public override void Update(AppSetting entity, CancellationToken cancellationToken = default)
        => throw new InvalidOperationException("Verwende UpdateSettingsAsync um Verschlüsselung sicherzustellen.");

    public override void UpdateRange(IEnumerable<AppSetting> entities, CancellationToken cancellationToken = default)
        => throw new InvalidOperationException("Verwende UpdateSettingsAsync um Verschlüsselung sicherzustellen.");

    public async Task AddSettingsAsync(AppSetting entity, CancellationToken cancellationToken = default)
    {
        entity.Value = _encryption.EncryptObject(entity.Value);
        entity.UpdatedAt = DateTime.UtcNow;

        await _context.AppSettings.AddAsync(entity, cancellationToken);
    }

    public async Task UpdateSettingsAsync(AppSetting entity, CancellationToken cancellationToken = default)
    {
        entity.Value = _encryption.EncryptObject(entity.Value);
        entity.UpdatedAt = DateTime.UtcNow;

        _context.AppSettings.Update(entity);
    }
}

