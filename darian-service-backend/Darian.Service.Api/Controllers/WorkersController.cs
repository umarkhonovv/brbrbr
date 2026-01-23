using Darian.Service.Api.Helpers;
using Darian.Service.Application.Common.Workers.Commands;
using Darian.Service.Application.Common.Workers.Queries;
using Darian.Service.Application.DTOs.Workers;
using Darian.Service.Application.Filter;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Darian.Service.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class WorkersController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetWorkers([FromQuery] WorkersFilterModel filterModel, CancellationToken cancellationToken)
    {
        var query = new GetWorkersQuery(filterModel);
        var result = await mediator.Send(query, cancellationToken);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = result
        });
    }

    [HttpGet("groups")]
    public async Task<IActionResult> GetWorkerGroups(CancellationToken cancellationToken)
    {
        var query = new GetWorkerGroupsQuery();
        var result = await mediator.Send(query, cancellationToken);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = result
        });
    }

    [HttpPost]
    public async Task<IActionResult> CreateWorker([FromBody] WorkerCreateDto workerCreateDto, CancellationToken cancellationToken)
    {
        var command = new CreateWorkerCommand(workerCreateDto);
        var result = await mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetWorkers), new { id = result.Id }, new Response()
        {
            Code = 201,
            Message = "Success",
            Data = result
        });
    }

    [HttpPatch]
    public async Task<IActionResult> UpdateWorker([FromBody] WorkerUpdateDto workerUpdateDto, CancellationToken cancellationToken)
    {
        var command = new UpdateWorkerCommand(workerUpdateDto);
        var result = await mediator.Send(command, cancellationToken);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = result
        });
    }

    [HttpDelete("{id:int}")]
    public async ValueTask<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        var command = new DeleteWorkerCommand(id);
        var data = await mediator.Send(command, cancellationToken);

        return Ok(new Response(data));
    }
}