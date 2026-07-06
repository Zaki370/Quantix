using Api.Extensions;
using Application.Features.LicenseCheck.Dtos;
using Application.Features.LicenseCheck.Queries;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v2;

public class LicenseController : BaseApiController
{    
    public LicenseController()
    {
    }

    [HttpGet("check")]
    public async Task<ActionResult<LicenseCheckResponseDto>> Check()
    {
        var result = await Mediator.Send(new GetLicenseCheckQuery());
        var res = result.ToApiResponse();
        return Ok(res);
    }
}
