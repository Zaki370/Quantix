using Api.Extensions;
using Api.Security.Attributes;
using Application.Features.Roles.Commands.CreateRole;
using Application.Features.Roles.Commands.DeleteRole;
using Application.Features.Roles.Commands.SetRolePermissions;
using Application.Features.Roles.Commands.UpdateRole;
using Application.Features.Roles.Queries.GetAllRoles;
using Application.Features.Roles.Queries.GetAvailablePermissions;
using Application.Features.Roles.Queries.GetRoleById;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v2;

[Authorize]
[ApiController]
[Route("api/v2/roles")]
public class RolesController : ControllerBase
{
    private ISender? _mediator;
    protected ISender Mediator => _mediator ??= HttpContext.RequestServices.GetRequiredService<ISender>();

    /// <summary>Alle Rollen mit ihren Permissions auflisten.</summary>
    [HasPermission(Permission.ManageRoles)]
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetAllRolesQuery(), cancellationToken);
        return Ok(result.ToApiResponse());
    }

    /// <summary>Einzelne Rolle abrufen.</summary>
    [HasPermission(Permission.ManageRoles)]
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetRoleByIdQuery(id), cancellationToken);
        if (result is null)
            return NotFound();

        return Ok(result.ToApiResponse());
    }

    /// <summary>Alle verfügbaren Permission-Werte abrufen.</summary>
    [HasPermission(Permission.ManageRoles)]
    [HttpGet("available-permissions")]
    public async Task<IActionResult> GetAvailablePermissions(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetAvailablePermissionsQuery(), cancellationToken);
        return Ok(result.ToApiResponse());
    }

    /// <summary>Neue Rolle anlegen.</summary>
    [HasPermission(Permission.ManageRoles)]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRoleCommand command, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result.ToApiResponse());
    }

    /// <summary>Beschreibung und Permissions einer Rolle aktualisieren.</summary>
    [HasPermission(Permission.ManageRoles)]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateRoleCommand command, CancellationToken cancellationToken)
    {
        command.Id = id;
        await Mediator.Send(command, cancellationToken);
        return NoContent();
    }

    /// <summary>Permissions einer Rolle direkt setzen (Replace).</summary>
    [HasPermission(Permission.ManageRoles)]
    [HttpPut("{id:guid}/permissions")]
    public async Task<IActionResult> SetPermissions(Guid id, [FromBody] List<string> permissions, CancellationToken cancellationToken)
    {
        await Mediator.Send(new SetRolePermissionsCommand { RoleId = id, Permissions = permissions }, cancellationToken);
        return NoContent();
    }

    /// <summary>Rolle löschen (nur wenn nicht IsSystem).</summary>
    [HasPermission(Permission.ManageRoles)]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await Mediator.Send(new DeleteRoleCommand(id), cancellationToken);
        return NoContent();
    }
}
