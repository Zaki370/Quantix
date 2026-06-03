using Api.Extensions;
using Api.Security.Attributes;
using Application.Common.Models;
using Application.Common.Queries;
using Application.Features.Users.Commands.CreateInviteByAdmin;
using Application.Features.Users.Commands.CreateUserByAdmin;
using Application.Features.Users.Commands.DeleteUserByAdmin;
using Application.Features.Users.Commands.SetUserPermissionsByAdmin;
using Application.Features.Users.Commands.SetUserStatusByAdmin;
using Application.Features.Users.Commands.UpdateUserByAdmin;
using Application.Features.Users.Dtos;
using Application.Features.Users.Queries.GetUserByIdByAdmin;
using Application.Features.Users.Queries.GetUserPermissions;
using Domain.Entities;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v2;

[ApiController]
[Route("api/v2/admin")]
public class AdminController : ControllerBase
{
    private ISender? _mediator;

    protected ISender Mediator => _mediator ??= HttpContext.RequestServices.GetRequiredService<ISender>();

    [HasPermission(Permission.ViewUsers)]
    [HttpGet("users")]
    public async Task<IActionResult> GetAllUsers(
          [FromServices] Application.Common.Interfaces.ICurrentUserService currentUserService,
          [FromQuery] string? filterBy,
          [FromQuery] string? filter,
          [FromQuery] string? sortBy,
          [FromQuery] string? sortDir = "asc",
          [FromQuery] int page = 1,
          [FromQuery] int pageSize = 20)
    {
        var result = await Mediator.Send(new GenericFilterQuery<User, UserResponseDto>
        {
            Params = new QueryParams
            {
                FilterBy = filterBy,
                Filter = filter,
                SortBy = sortBy,
                SortDir = sortDir,
                Page = page,
                PageSize = pageSize,
            }
        });

        return Ok(result.ToApiResponse());
    }

    [HasPermission(Permission.ViewUsers)]
    [HttpGet("users/{id:guid}")]
    public async Task<IActionResult> GetUserById(Guid id)
    {
        var result = await Mediator.Send(new GetUserByIdByAdminQuery(id));
        return Ok(result.ToApiResponse());
    }

    [HasPermission(Permission.ManageUsers)]
    [HttpPost("users")]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserByAdminCommand command)
    {
        var result = await Mediator.Send(command);
        return Ok(result.ToApiResponse());
    }

    [HasPermission(Permission.ManageUsers)]
    [HttpPost("users/invite")]
    public async Task<ActionResult> InviteUserByAdmin([FromBody] CreateInviteByAdminCommand command)
    {
        var result = await Mediator.Send(command);
        return Ok(result.ToApiResponse());
    }

    [HasPermission(Permission.ManageUsers)]
    [HttpPut("users/{id:guid}")]
    public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UpdateUserByAdminCommand command)
    {
        command.Id = id;
        var result = await Mediator.Send(command);
        return Ok(result.ToApiResponse());
    }

    [HasPermission(Permission.ManageUsers)]
    [HttpPut("users/{id:guid}/status")]
    public async Task<IActionResult> UpdateUserStatus(Guid id, [FromBody] UpdateUserStatusByAdminCommand command)
    {
        command.Id = id;
        var result = await Mediator.Send(command);
        return Ok(result.ToApiResponse());
    }

    [HasPermission(Permission.ManageUsers)]
    [HttpDelete("users/{id:guid}")]
    public async Task<IActionResult> DeleteUser(Guid id)
    {
        await Mediator.Send(new DeleteUserByAdminCommand(id));
        return NoContent();
    }

    [HasPermission(Permission.ManageUsers)]
    [HttpPut("users/{id:guid}/permissions")]
    public async Task<IActionResult> SetUserPermissions(Guid id, [FromBody] SetUserPermissionsByAdminCommand command)
    {
        command.Id = id;
        await Mediator.Send(command);
        return NoContent();
    }

    [HasPermission(Permission.ViewUsers)]
    [HttpGet("users/{id:guid}/permissions")]
    public async Task<IActionResult> GetUserPermissions(Guid id, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetUserPermissionsQuery(id), cancellationToken);
        return Ok(result.ToApiResponse());
    }
}
