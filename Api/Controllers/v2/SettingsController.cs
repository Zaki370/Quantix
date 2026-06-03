using Api.Extensions;
using Api.Security.Attributes;
using Application.Features.Settings.Commands.UpdateSettings;
using Application.Features.Settings.Queries.GetSettings;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Api.Controllers.v2;

[ApiController]
[Route("api/v2/settings")]
public class SettingsController : ControllerBase
{
    private ISender? _mediator;
    protected ISender Mediator => _mediator ??= HttpContext.RequestServices.GetRequiredService<ISender>();

    [HasPermission(Permission.ManageSettings)]
    [HttpPost("{key}")]
    public async Task<ActionResult<object>> SaveSettings(string key, [FromBody] JsonElement data)
    {
        var json = data.GetRawText();

        var cmd = new UpdateSettingsCommand
        {
            Key = key,
            Value = json
        };

        var result = await Mediator.Send(cmd);

        return Ok((new
        {
            key,
            saved = result,
        }).ToApiResponse());
    }

    [HasPermission(Permission.ManageSettings)]
    [HttpGet("{key}")]
    public async Task<IActionResult> GetSettings(string key)
    {
        var query = new GetSettingsQuery { Key = key };
        var json = await Mediator.Send(query);

        if (json == null)
        {
            return NotFound(new
            {
                status = 404,
                message = "Einstellung nicht gefunden"
            });
        }
        var res = json.ToApiResponse();

        return Ok(res);
    }
}
