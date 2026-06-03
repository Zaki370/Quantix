using Application.Dtos;
using Application.Features.Admin.Commands.SaveSettings;
using Application.Features.Admin.Queries.GetSettings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Api.Controllers.v1;

[Authorize(Roles = "Admin")]
public class SettingsControllerV1 : BaseApiController
{
    public SettingsControllerV1()
    {
    }

    [HttpGet("debug")]
    public ActionResult<object> DebugAuth()
    {
        var response = new
        {
            Authenticated = User.Identity?.IsAuthenticated,
            Claims = User.Claims.Select(c => new { c.Type, c.Value })
        };

        return Ok(response);
    }

    [HttpPost("{key}")]
    public async Task<ActionResult<object>> SaveSettings(string key, [FromBody] JsonElement data)
    {
        var json = data.GetRawText();

        var cmd = new SaveSettingsCommand
        {
            Key = key,
            Value = json
        };

        var result = await Mediator.Send(cmd);

        return Ok(new
        {
            key,
            saved = result
        });
    }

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

        // Wichtig: RAW JSON zurückgeben
        return Content(json, "application/json");
    }
}
