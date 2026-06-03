using Application.Features.SubCategory.Commands.CreateSubCategory;
using Application.Features.SubCategory.Commands.DeleteSubCategory;
using Application.Features.SubCategory.Commands.UpdateSubCategory;
using Application.Features.SubCategory.Queries.GetAllSubCategories;
using Application.Features.SubCategory.Queries.GetSubCategoryById;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v1;

[Authorize(Roles = "Admin")]
public class SubCategoryController : BaseApiController
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] Language lang)
        => Ok(await Mediator.Send(new GetAllSubCategoriesQuery(lang)));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, [FromQuery] Language lang)
        => Ok(await Mediator.Send(new GetSubCategoryByIdQuery(id, lang)));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSubCategoryCommand command)
        => Ok(await Mediator.Send(command));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateSubCategoryCommand command)
    {
        command.Id = id;
        return Ok(await Mediator.Send(command));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await Mediator.Send(new DeleteSubCategoryCommand(id));
        return Ok();
    }
}