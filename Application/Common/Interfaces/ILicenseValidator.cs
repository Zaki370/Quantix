namespace Application.Common.Interfaces;

public interface ILicenseValidator
{
    bool ValidateLicenseResponse(string responseContent);
    string GenerateLicenseRequest();
}