using System.ComponentModel.DataAnnotations;
using Darian.Service.Api.Helpers;
using Darian.Service.Application.Common.Warehouses.Commands;
using Darian.Service.Application.Common.Warehouses.Queries;
using Darian.Service.Application.DTOs.Warehouses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Darian.Service.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BinLocationsController(IMediator mediator) : ControllerBase
{
    //GET api/BinLocations
    [HttpGet]
    public async Task<IActionResult> GetBinLocations([FromQuery] string? name, [FromQuery] [Required] int warehouseId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetBinLocationsQuery(name, warehouseId), cancellationToken);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = result
        });
    }


    [HttpPost]
    public async Task<IActionResult> CreateBinLocationCell([FromBody] BinLocationCreateDto binLocationCellCreateDto,
        CancellationToken cancellationToken)
    {
        var command = new CreateBinLocationCommand(binLocationCellCreateDto);
        var result = await mediator.Send(command, cancellationToken);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = result
        });
    }

    //PATCH api/BinLocations

    [HttpPatch]
    public async Task<IActionResult> UpdateBinLocation([FromBody] BinLocationUpdateDto binLocationUpdateDto, CancellationToken cancellationToken)
    {
        var command = new UpdateBinLocationCommand(binLocationUpdateDto);
        var result = await mediator.Send(command, cancellationToken);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = result
        });
    }

    [HttpGet("cells")]
    public async Task<IActionResult> GetBinLocationsCells([FromQuery] string? name, [FromQuery] [Required] int binLocationId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetBinLocationCellsQuery(name, binLocationId), cancellationToken);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = result
        });
    }


    [HttpPost("cells")]
    public async Task<IActionResult> CreateBinLocationCell([FromBody] BinLocationCellCreateDto binLocationCellCreateDto,
        CancellationToken cancellationToken)
    {
        var command = new CreateBinLocationCellCommand(binLocationCellCreateDto);
        var result = await mediator.Send(command, cancellationToken);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = result
        });
    }

    [HttpPatch("cells")]
    public async Task<IActionResult> UpdateBinLocationCell([FromBody] BinLocationCellUpdateDto binLocationCellUpdateDto,
        CancellationToken cancellationToken)
    {
        var command = new UpdateBinLocationCellCommand(binLocationCellUpdateDto);
        var result = await mediator.Send(command, cancellationToken);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = result
        });
    }
}