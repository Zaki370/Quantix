using Application.Common.Interfaces;
using Application.Features.LicenseCheck.Dtos;
using Application.Features.LicenseCheck.Queries;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Api.Controllers.v1;


public class LicenseControllerV1 : BaseApiController
{
    private readonly ILicenseService _licenseService;

    public LicenseControllerV1(ILicenseService licenseService)
    {
        _licenseService = licenseService;
    }

    [HttpGet("check")]
    public async Task<ActionResult<LicenseCheckResponseDto>> Check()
    {
        var result = await Mediator.Send(new GetLicenseCheckQuery());
        return Ok(result);
    }

    [HttpGet("status_alt")]
    public async Task<ActionResult<object>> GetStatus_Old()
    {
        var isValid = true; // await _licenseCache.IsValidAsync();

        return Ok(new
        {
            apiOnline = true,
            licenseValid = isValid,
            userAuthenticated = true,   // später durch echte Auth ersetzen
            userRole = UserRole.Admin.ToString()
        });
    }


    [HttpGet("status")]
    public async Task<ActionResult<object>> GetStatus()
    {
        var isValid = true; // await _licenseCache.IsValidAsync();

        // 1) AccessToken prüfen
        var user = HttpContext.User;
        var isAuthenticated = user?.Identity?.IsAuthenticated ?? false;

        string? role = null;

        if (isAuthenticated)
        {
            role = user.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
        }

        return Ok(new
        {
            apiOnline = true,
            licenseValid = isValid,
            userAuthenticated = isAuthenticated,
            userRole = role
        });
    }


    [AllowAnonymous]
    [HttpPost("request")]
    public async Task<ActionResult<object>> GenerateRequest()
    {
        await _licenseService.GenerateLicenseRequestAsync();

        //_licenseCache.Invalidate();

        return Ok(new
        {
            message = "License request wurde generiert",
            path = "Api/License/license-request.lic"
        });
    }

    [AllowAnonymous]
    [HttpPost("reload")]
    public async Task<ActionResult<object>> ReloadLicense()
    {
        //_licenseCache.Invalidate();
        //var isValid = await _licenseCache.IsValidAsync();
        var isValid = true;
        return Ok(new
        {
            isValid = isValid,
            message = isValid
                ? "Lizenz neu geladen und gültig"
                : "Lizenz noch immer ungültig"
        });
    }
}
