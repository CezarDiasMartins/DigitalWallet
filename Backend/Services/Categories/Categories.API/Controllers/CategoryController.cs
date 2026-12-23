using Categories.Application.Responses;
using Categories.Application.UseCases.Categories.Commands.Create;
using Categories.Application.UseCases.Categories.Commands.Delete;
using Categories.Application.UseCases.Categories.Commands.Update;
using Categories.Application.UseCases.Categories.Queries.Get;
using Categories.Application.UseCases.Categories.Queries.GetAll;
using Categories.Application.UseCases.Categories.Queries.List;
using Categories.Application.UseCases.Categories.Responses;
using Categories.Application.UseCases.Categories.Queries.CategoryExists;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Categories.API.Controllers;

[ApiController]
[Route("api/category")]
public sealed class CategoryController(ISender sender) : ControllerBase
{
    [HttpPost("list")]
    public async Task<ActionResult<GenericListPagedResponse<CategoryResponse>>> List([FromBody] ListCategoriesQuery query, CancellationToken cancellationToken)
    {
        var response = await sender.Send(query, cancellationToken);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GenericDataResponse<IEnumerable<CategoryResponse>>>> GetAll(CancellationToken cancellationToken)
    {
        var response = await sender.Send(new GetCategoriesQuery(), cancellationToken);
        return Ok(response);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<GenericDataResponse<CategoryResponse>>> GetById([FromRoute] int id, CancellationToken cancellationToken)
    {
        var response = await sender.Send(new GetCategoryByIdQuery { Id = id }, cancellationToken);
        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<GenericNoDataResponse>> Create([FromBody] CreateCategoryCommand command, CancellationToken cancellationToken)
    {
        var response = await sender.Send(command, cancellationToken);
        return Ok(response);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<GenericNoDataResponse>> Update([FromRoute] int id, [FromBody] UpdateCategoryCommand command, CancellationToken cancellationToken)
    {
        command.Id = id;
        var response = await sender.Send(command, cancellationToken);
        return Ok(response);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<GenericNoDataResponse>> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        var response = await sender.Send(new DeleteCategoryCommand { Id = id }, cancellationToken);
        return Ok(response);
    }

    [HttpGet("/internal/categories/{categoryId:int}/exists")]
    public async Task<ActionResult<bool>> CategoryExists([FromRoute] int categoryId, CancellationToken cancellationToken)
    {
        return Ok(await sender.Send(new CategoryExistsQuery(categoryId), cancellationToken));
    }
}