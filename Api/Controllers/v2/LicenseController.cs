using Api.Extensions;
using Application.Features.LicenseCheck.Dtos;
using Application.Features.LicenseCheck.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v2;

[ApiController]
[Route("api/v2/license")]
public class LicenseController : ControllerBase
{
    private ISender? _mediator;
    protected ISender Mediator => _mediator ??= HttpContext.RequestServices.GetRequiredService<ISender>();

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
