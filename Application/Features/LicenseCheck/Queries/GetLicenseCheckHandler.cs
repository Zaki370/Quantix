using Application.Common.Interfaces;
using Application.Features.LicenseCheck.Dtos;
using Application.Features.LicenseCheck.Queries;
using MediatR;

public sealed class GetLicenseCheckHandler
    : IRequestHandler<GetLicenseCheckQuery, LicenseCheckResponseDto>
{
    private const string CacheKey = "license_valid";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

    private readonly ILicenseService _licenseService;
    private readonly ILicenseValidator _licenseValidator;
    private readonly IMemoryCacheService _cache;

    public GetLicenseCheckHandler(
        ILicenseService licenseService,
        ILicenseValidator licenseValidator,
        IMemoryCacheService cache)
    {
        _licenseService   = licenseService;
        _licenseValidator = licenseValidator;
        _cache            = cache;
    }

    public async Task<LicenseCheckResponseDto> Handle(
        GetLicenseCheckQuery request,
        CancellationToken cancellationToken)
    {
        
        var isValid = await _cache.GetOrCreateAsync(
            CacheKey,
            () => _licenseService.IsLicenseValidAsync(),
            CacheDuration);

        return new LicenseCheckResponseDto
        {
            Ok      = isValid,
            Reason  = isValid ? "OK" : "LICENSE_INVALID",
            Message = isValid ? "" : "Die Lizenz ist ungültig oder abgelaufen."
        };
    }
}
