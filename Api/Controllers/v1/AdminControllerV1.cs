using Application.Dtos;
using Application.Features.Addresses.Dtos;
using Application.Features.Admin.Commands.UpdateIdleTimeout;
using Application.Features.Admin.Queries.GetCustomerAddresses;
using Application.Features.Admin.Queries.GetCustomers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v1;

[Authorize(Roles = "Admin")]
public class AdminControllerV1 : BaseApiController
{
    
    
    

    // -------------------------------------------------------
    // CUSTOMERS
    // -------------------------------------------------------

    [HttpGet("customers")]
    public async Task<ActionResult<List<CustomerDto>>> GetCustomers()
    {
        var result = await Mediator.Send(new GetCustomersQuery());
        return Ok(result);
    }

    [HttpGet("customers/{customerId}/addresses")]
    public async Task<ActionResult<List<AddressDto>>> GetCustomerAddresses(Guid customerId)
    {
        var result = await Mediator.Send(new GetCustomerAddressesQuery { CustomerId = customerId });
        return Ok(result);
    }

    // -------------------------------------------------------
    // SETTINGS
    // -------------------------------------------------------

    [HttpPost("settings/idle-timeout")]
    public async Task<IActionResult> SetIdleTimeout([FromBody] int minutes)
    {
        if (minutes < 1 || minutes > 480)
        {
            return BadRequest(new
            {
                status = 400,
                message = "Timeout muss zwischen 1 und 480 Minuten liegen"
            });
        }

        await Mediator.Send(new UpdateIdleTimeoutCommand { Minutes = minutes });
        return NoContent();
    }
}
