using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Dtos;
using Domain.Entities;
using Domain.Enums;
using System.Text.Json;
using Domain.Extensions;
using System.Data;

namespace Infrastructure.Services;

public class SettingsService : ISettingsService
{
    private readonly IAppSettingsRepositoryQuery _query;
    private readonly IUnitOfWork _uow;

    public SettingsService(
        IAppSettingsRepositoryQuery query,
        IUnitOfWork uow)
    {
        _query = query;
        _uow = uow;
    }

    public async Task<T?> GetAsync<T>(SettingTab tab, CancellationToken ct = default)
    {
        var key = tab.ToKey();
        var setting = await _query.GetByKeyAsync(key, ct);

        if (setting?.Value is null)
            return default;

        try
        {
            // 1. Erstes Unescape (weil Value ein JSON-String ist)
            var unescaped = JsonSerializer.Deserialize<string>(setting.Value);

            // 2. Jetzt echtes JSON deserialisieren
            return JsonSerializer.Deserialize<T>(unescaped!);
        }
        catch (Exception exc)
        {
            Console.WriteLine(exc);
            return default;
        }
    }
}
