using Darian.Service.Api.Helpers;
using Darian.Service.Application.Common.InventoryTransferStatuses.Commands;
using Darian.Service.Application.Common.InventoryTransferStatuses.Queries;
using Darian.Service.Application.DTOs.InventoryTransferStatuses;
using Darian.Service.Application.Filter;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Darian.Service.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
[Authorize]

public class InventoryTransferStatusesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async ValueTask<IActionResult> Get([FromQuery] InventoryTransferStatusesFilterModel filterModel, CancellationToken cancellationToken)
    {
        var query = new GetInventoryTransferStatusQuery(filterModel);
        var data = await mediator.Send(query, cancellationToken);

        return Ok(new Response(data));
    }

    [HttpPost]
    public async ValueTask<IActionResult> Post([FromBody] InventoryTransferStatusCreateDto transferStatus, CancellationToken cancellationToken)
    {
        var command = new CreateInventoryTransferStatusCommand(transferStatus);
        var data = await mediator.Send(command, cancellationToken);

        return Ok(new Response(data));
    }

    [HttpPatch]
    public async ValueTask<IActionResult> Patch([FromBody] InventoryTransferStatusUpdateDto transferStatus, CancellationToken cancellationToken)
    {
        var command = new UpdateInventoryTransferStatusCommand(transferStatus);
        var data = await mediator.Send(command, cancellationToken);

        return Ok(new Response(data));
    }

    [HttpDelete("{id:int}")]
    public async ValueTask<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        var command = new DeleteInventoryTransferStatusCommand(id);
        var data = await mediator.Send(command, cancellationToken);

        return Ok(new Response(data));
    }
}