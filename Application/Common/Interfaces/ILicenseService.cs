using Application.Common.Models;

namespace Application.Common.Interfaces;

public interface ILicenseService
{
    Task<bool> IsLicenseValidAsync();
    Task GenerateLicenseRequestAsync();
}