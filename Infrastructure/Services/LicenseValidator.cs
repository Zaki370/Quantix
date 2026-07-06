using System.Globalization;
using System.Text.Json;
using Application.Common.Interfaces;
using Domain.Entities.Licensing;
using Infrastructure.Security;

namespace Infrastructure.Services;

public class LicenseValidator : ILicenseValidator
{
    private readonly IHardwareInfo _hardwareInfo;
    private readonly LicenseSignatureVerifier _signatureVerifier;

    public LicenseValidator(
        IHardwareInfo hardwareInfo,
        LicenseSignatureVerifier signatureVerifier)
    {
        _hardwareInfo = hardwareInfo;
        _signatureVerifier = signatureVerifier;
    }

    public string GenerateLicenseRequest()
    {
        var request = new LicenseRequest
        {
            HardwareId = _hardwareInfo.GetHardwareId(),
            GeneratedAt = DateTime.UtcNow.ToString("o"),
            MachineName = Environment.MachineName
        };

        return JsonSerializer.Serialize(request);
    }

    public bool ValidateLicenseResponse(string responseContent)
    {
        if (string.IsNullOrWhiteSpace(responseContent))
            return false;

        try
        {
            LicenseResponse? response = JsonSerializer.Deserialize<LicenseResponse>(responseContent);
            if (response == null || string.IsNullOrWhiteSpace(response.License) || string.IsNullOrWhiteSpace(response.Signature))
                return false;

            if (!_signatureVerifier.Verify(response.License, response.Signature))
                return false;

            LicenseData? data = JsonSerializer.Deserialize<LicenseData>(response.License);
            if (data == null)
                return false;

            if (!DateTimeOffset.TryParse(data.Expiry, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var expiry))
                return false;

            if (expiry.UtcDateTime < DateTime.UtcNow)
                return false;

            if (!DateTimeOffset.TryParse(data.GeneratedAt, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var generatedAt))
                return false;

            if (generatedAt > DateTime.Now.AddHours(24))
                return false;

            string currentHwId = _hardwareInfo.GetHardwareId();

            if (data.HardwareId == currentHwId)
                return true;

            if (data.AllowedHwIds != null && data.AllowedHwIds.Contains(currentHwId))
                return true;

            return false;
        }
        catch
        {
            return false;
        }
    }
}
