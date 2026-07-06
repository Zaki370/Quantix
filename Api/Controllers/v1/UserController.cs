using Application.Common.Models;
using Application.Common.Queries;
using Application.Features.Users.Commands.CreateInviteByAdmin;
using Application.Features.Users.Commands.CreateUserByAdmin;
using Application.Features.Users.Commands.DeleteUserByAdmin;
using Application.Features.Users.Commands.DisableMfa;
using Application.Features.Users.Commands.SetUserStatusByAdmin;
using Application.Features.Users.Commands.UpdateUserByAdmin;
using Application.Features.Users.Dtos;
using Application.Features.Users.Queries.GetUserByIdByAdmin;
using Domain.Entities.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v1;

[Authorize(Roles = "Admin")]
public class UserController : BaseApiController
{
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
                Filter   = filter,
                SortBy   = sortBy,
                SortDir  = sortDir,
                Page     = page,
                PageSize = pageSize,
            }
        });

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetUserById(Guid id)
    {
        var result = await Mediator.Send(new GetUserByIdByAdminQuery(id));
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserByAdminCommand command)
    {
        var result = await Mediator.Send(command);
        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UpdateUserByAdminCommand command)
    {
        command.Id = id;
        var result = await Mediator.Send(command);
        return Ok(result);
    }

    [HttpPut("{id:guid}/status")]
    public async Task<IActionResult> UpdateUserStatus(Guid id, [FromBody] UpdateUserStatusByAdminCommand command)
    {
        command.Id = id;
        var result = await Mediator.Send(command);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteUser(Guid id)
    {
        await Mediator.Send(new DeleteUserByAdminCommand(id));
        return NoContent();
    }

    [HttpPost("invite")]
    public async Task<ActionResult> InviteUserByAdmin([FromBody] CreateInviteByAdminCommand command)
    {
        var result = await Mediator.Send(command);
        return Ok(result);
    }

    [HttpPost("mfa/disable")]
    public async Task<IActionResult> DisableMfa()
    {
        await Mediator.Send(new DisableMfaCommand());
        return NoContent();
    }
}