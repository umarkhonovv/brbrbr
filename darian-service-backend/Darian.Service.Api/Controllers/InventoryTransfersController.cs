using Darian.Service.Api.Helpers;
using Darian.Service.Application.Common.InventoryTransfers.Commands;
using Darian.Service.Application.Common.InventoryTransfers.Queries;
using Darian.Service.Application.DTOs.InventoryTransfers;
using Darian.Service.Application.Filter;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Darian.Service.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class InventoryTransfersController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async ValueTask<IActionResult> Get([FromQuery] InventoryTransfersFilterModel filter, CancellationToken cancellationToken)
    {
        var query = new GetInventoryTransferQuery(filter);
        var data = await mediator.Send(query, cancellationToken);

        return Ok(new Response(data));
    }

    [HttpPost]
    public async ValueTask<IActionResult> Post([FromBody] InventoryTransferCreateDto create, CancellationToken cancellationToken)
    {
        var command = new CreateInventoryTransferCommand(create);
        var data = await mediator.Send(command, cancellationToken);

        return Ok(new Response(data));
    }

    [HttpPatch]
    public async ValueTask<IActionResult> Patch([FromBody] InventoryTransferUpdateDto update, CancellationToken cancellationToken)
    {
        var command = new UpdateInventoryTransferCommand(update);
        var data = await mediator.Send(command, cancellationToken);

        return Ok(new Response(data));
    }

    [HttpPatch("status")]
    public async ValueTask<IActionResult> PatchStatus([FromBody] InventoryTransferRequestStatusUpdateDto update, CancellationToken cancellationToken)
    {
        var command = new UpdateInventoryTransferStatusCommand(update);
        var data = await mediator.Send(command, cancellationToken);

        return Ok(new Response(data));
    }

    [HttpDelete("{id:int}")]
    public async ValueTask<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        var command = new DeleteInventoryTransferCommand(id);
        var data = await mediator.Send(command, cancellationToken);

        return Ok(new Response(data));
    }
}