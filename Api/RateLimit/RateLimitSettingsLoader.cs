using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Entities.Settings.security;
using Domain.Entities.Settings.security;
using Domain.Enums;
using Domain.Extensions;
using System.Text.Json;

namespace Api.RateLimit;

/// <summary>
/// Lädt RateLimitSettings aus dem DB-Setting "security" via Cache.
/// Fällt auf Defaults zurück wenn kein Eintrag vorhanden.
/// </summary>
public class RateLimitSettingsLoader
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);
    private const string CacheKey = "ratelimit_settings";

    private readonly IAppSettingsRepositoryQuery _settingsQuery;
    private readonly IMemoryCacheService _cache;

    public RateLimitSettingsLoader(
        IAppSettingsRepositoryQuery settingsQuery,
        IMemoryCacheService cache)
    {
        _settingsQuery = settingsQuery;
        _cache = cache;
    }

    public async Task<RateLimitSettings> LoadAsync(CancellationToken ct = default)
    {
        return await _cache.GetOrCreateAsync(
            CacheKey,
            async () =>
            {
                var setting = await _settingsQuery.GetByKeyAsync(
                    SettingTab.Security.ToKey(), ct);

                if (setting?.Value is null)
                    return new RateLimitSettings(); // Defaults aus Klasse

                try
                {
                    var root = JsonSerializer.Deserialize<SecuritySettingsRoot>(
                        setting.Value,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    return root?.rateLimit ?? new RateLimitSettings();
                }
                catch
                {
                    return new RateLimitSettings();
                }
            },
            CacheDuration);
    }

    // Hilfsklasse zum Deserialisieren des Security-JSON-Root
    private sealed class SecuritySettingsRoot
    {
        public RateLimitSettings? rateLimit { get; set; }
    }
}
