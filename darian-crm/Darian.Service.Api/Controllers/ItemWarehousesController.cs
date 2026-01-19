using Darian.Service.Api.Helpers;
using Darian.Service.Application.Common.Items.Commands;
using Darian.Service.Application.Common.Items.Queries;
using Darian.Service.Application.DTOs.Item;
using Darian.Service.Application.Filter;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Darian.Service.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ItemWarehousesController(IMediator mediator) : ControllerBase
{
    // GET api/ItemWarehouses
    [HttpGet]
    public async Task<IActionResult> GetItemWarehouses([FromQuery] ItemWarehouseFilterModel itemsFilterModel,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetItemWarehousesQuery(itemsFilterModel), cancellationToken);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = result
        });
    }

    // POST api/ItemWarehouses
    [HttpPost]
    public async Task<IActionResult> CreateItemWarehouse([FromBody] ItemWarehouseCreateDto itemWarehouseCreateDto,
        CancellationToken cancellationToken)
    {
        var command = new CreateItemWarehouseCommand(itemWarehouseCreateDto);
        var result = await mediator.Send(command, cancellationToken);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = result
        });
    }

    // PATCH api/ItemWarehouses
    [HttpPatch]
    public async Task<IActionResult> UpdateItemWarehouse([FromBody] ItemWarehouseUpdateDto itemWarehouseUpdateDto,
        CancellationToken cancellationToken)
    {
        var command = new UpdateItemWarehouseCommand(itemWarehouseUpdateDto);
        var result = await mediator.Send(command, cancellationToken);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = result
        });
    }
    
}