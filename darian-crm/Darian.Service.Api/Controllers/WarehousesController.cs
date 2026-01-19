using Darian.Service.Api.Helpers;
using Darian.Service.Application.Common.Warehouses.Commands;
using Darian.Service.Application.Common.Warehouses.Queries;
using Darian.Service.Application.DTOs.Warehouses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Darian.Service.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class WarehousesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetWarehouses([FromQuery] string? name, int? branchId, CancellationToken cancellationToken)
    {
        return Ok(new Response
        {
            Data = await mediator.Send(new GetWarehousesQuery(name, branchId), cancellationToken),
            Message = "Success",
            Code = 200
        });
    }

    [HttpPost]
    public async Task<IActionResult> CreateWarehouse([FromBody] WarehouseCreateDto dto, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateWarehouseCommand(dto), cancellationToken);
        return Ok(new Response
        {
            Data = result,
            Message = "Success",
            Code = 201
        });
    }

    //PATCH api/warehouses
    [HttpPatch]
    public async Task<IActionResult> UpdateWarehouse([FromBody] WarehouseUpdateDto dto, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new UpdateWarehouseCommand(dto), cancellationToken);
        return Ok(new Response
        {
            Data = result,
            Message = "Success",
            Code = 200
        });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DeleteWarehouseCommand(id), cancellationToken);
        return Ok(new Response
        {
            Data = result,
            Message = "Success",
            Code = 200
        });
    }
}