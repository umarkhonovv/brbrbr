using Darian.Service.Api.Helpers;
using Darian.Service.Application.Common.Items.Commands;
using Darian.Service.Application.Common.Items.Queries;
using Darian.Service.Application.Common.Items.Service;
using Darian.Service.Application.DTOs.Item;
using Darian.Service.Application.Filter;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Darian.Service.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ItemsController(IMediator mediator, IItemsService itemsService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] ItemsFilterModel filterModel, CancellationToken cancellationToken)
    {
        var query = new GetItemsQuery(filterModel);
        var result = await mediator.Send(query);
        return Ok(new Response
        {
            Data = result,
            Message = "Success",
            Code = 200
        });
    }

    /*[HttpGet("categories")]
    public async Task<IActionResult> GetCategories(CancellationToken cancellationToken)
    {
        var query = new GetItemCategoriesQuery();
        var result = await mediator.Send(query, cancellationToken);
        return Ok(new Response
        {
            Data = result,
            Message = "Success",
            Code = 200
        });
    }*/

    [HttpGet("brands")]
    public async Task<IActionResult> GetBrands(CancellationToken cancellationToken)
    {
        var query = new GetItemBrandsQuery();
        var result = await mediator.Send(query, cancellationToken);
        return Ok(new Response
        {
            Data = result,
            Message = "Success",
            Code = 200
        });
    }

    [HttpGet("groups")]
    public async Task<IActionResult> GetGroups(CancellationToken cancellationToken)
    {
        var query = new GetItemGroupsQuery();
        var result = await mediator.Send(query, cancellationToken);
        return Ok(new Response
        {
            Data = result,
            Message = "Success",
            Code = 200
        });
    }
    
    [HttpGet("models/{brandId}")]
    public async Task<IActionResult> GetModels([FromRoute] int brandId, [FromQuery] string? name, CancellationToken cancellationToken)
    {
        var query = new GetItemModelsQuery(brandId, name);
        var result = await mediator.Send(query, cancellationToken);
        return Ok(new Response
        {
            Data = result,
            Message = "Success",
            Code = 200
        });
    }

    [HttpPost("model")]
    public async Task<IActionResult> PostModels([FromBody] ItemModelCreateDto dto, CancellationToken cancellationToken)
    {
        var query = new CreateItemModelCommand(dto);
        var result = await mediator.Send(query, cancellationToken);
        return Ok(new Response
        {
            Data = result,
            Message = "Success",
            Code = 200
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ItemCreateDto itemCreateDto, CancellationToken cancellationToken)
    {
        var command = new CreateItemCommand(itemCreateDto);
        var result = await mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = result.Id }, new Response
        {
            Data = result,
            Message = "Success",
            Code = 201
        });
    }

    [HttpPatch]
    public async Task<IActionResult> Update([FromBody] ItemUpdateDto itemUpdateDto, CancellationToken cancellationToken)
    {
        var command = new UpdateItemCommand(itemUpdateDto);
        var result = await mediator.Send(command, cancellationToken);
        return Ok(new Response
        {
            Data = result,
            Message = "Success",
            Code = 200
        });
    }

    [HttpDelete("{id:int}")]
    public async ValueTask<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        var command = new DeleteItemCommand(id);
        var data = await mediator.Send(command, cancellationToken);

        return Ok(new Response(data));
    }

    [HttpPost("upload-excel")]
    public async ValueTask<IActionResult> UploadExcelAsync(IFormFile file, CancellationToken cancellationToken = default)
    {
        var result = await itemsService.ImportItemsFromExcelAsync( file, cancellationToken);
        return Ok(result);
    }

    //[HttpPost("default-brand-models")]
    //public async ValueTask<IActionResult> PostDefaultBrandModels(CancellationToken cancellationToken)
    //{
    //    await itemsService.CreateDefaultBrandModels(cancellationToken);

    //    return Ok(new Response(null));
    //}
}