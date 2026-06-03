using Application.Common.Interfaces;
using Application.Common.Settings;
using Microsoft.Extensions.Options;

namespace Infrastructure.Services;

public class LicenseService : ILicenseService
{
    private readonly ILicenseValidator _licenseValidator;
    private readonly IMemoryCacheService _cache;
    private readonly TimeSpan _cacheDuration;
    private readonly string _licenseFolder;
    private readonly string _requestFilePath;
    private readonly string _responseFilePath;

    public LicenseService(ILicenseValidator licenseValidator, IOptions<LicenseSettings> settings, IMemoryCacheService cache)
    {
        _licenseValidator = licenseValidator;
        _cache = cache;

        // bin/Debug/net8.0 → Projektordner
        var projectDir = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory)!.Parent!.Parent!.FullName;

        // Projektordner → Solution-Ebene
        var apiDir = Directory.GetParent(projectDir)!.FullName;
        var solutionDir = Directory.GetParent(apiDir)!.FullName;

        var rawFolder = settings.Value.LicenseFolder ?? "License";

        // Immer Solution-Ebene + Ordnername
        _licenseFolder = Path.Combine(solutionDir, rawFolder);

        _requestFilePath = Path.Combine(_licenseFolder, settings.Value.RequestFileName);
        _responseFilePath = Path.Combine(_licenseFolder, settings.Value.ResponseFileName);

        Directory.CreateDirectory(_licenseFolder);

        _cacheDuration = TimeSpan.FromHours(settings.Value.CacheHours);
    }

    public async Task<bool> IsLicenseValidAsync()
    {
        // Use cache to avoid reading files/validating repeatedly
        // If response file exists, include last write time in cache key so cache invalidates when file changes
        if (!File.Exists(_requestFilePath))
        {
            await GenerateLicenseRequestAsync();
            return false;
        }

        if (!File.Exists(_responseFilePath))
            return false;

        var lastWrite = File.GetLastWriteTimeUtc(_responseFilePath).Ticks;
        var cacheKey = $"license:is_valid:{lastWrite}";

        return await _cache.GetOrCreateAsync(cacheKey, async () =>
        {
            string responseContent = await File.ReadAllTextAsync(_responseFilePath);
            return _licenseValidator.ValidateLicenseResponse(responseContent);
        }, _cacheDuration);
    }

    public async Task GenerateLicenseRequestAsync()
    {
        string requestContent = _licenseValidator.GenerateLicenseRequest();
        await File.WriteAllTextAsync(_requestFilePath, requestContent);
        // Invalidate cached status/valid keys (they depend on files)
        await _cache.RemoveAsync("license:is_valid");
        await _cache.RemoveAsync("license:status");
    }
}
