using Darian.Service.Api.Helpers;
using Darian.Service.Application.Common.Tasks.Commands;
using Darian.Service.Application.Common.Tasks.Queries;
using Darian.Service.Application.DTOs.Tasks;
using Darian.Service.Application.Filter;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Darian.Service.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController(
    IMediator mediator
    ) : ControllerBase
{
    [HttpGet]
    public async ValueTask<IActionResult> Get([FromQuery] TaskFilterModel filter, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new GetTasksQuery(filter), cancellationToken);
        return Ok(new Response(data));
    }

    [HttpPost]
    public async ValueTask<IActionResult> Post([FromBody] TaskCreateDto request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new CreateTaskCommand(request), cancellationToken);
        return Ok(new Response(data));
    }

    [HttpPut]
    public async ValueTask<IActionResult> Put([FromBody] TaskUpdateDto request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new UpdateTaskCommand(request), cancellationToken);
        return Ok(new Response(data));
    }

    [HttpPatch]
    public async ValueTask<IActionResult> Patch([FromBody] TaskStatusUpdateDto request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new UpdateTaskStatusCommand(request), cancellationToken);
        return Ok(new Response());
    }

    [HttpDelete("{id:int}")]
    public async ValueTask<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteTaskCommand(id), cancellationToken);
        return Ok(new Response());
    }

    [HttpPost("comments")]
    public async ValueTask<IActionResult> PostComment([FromBody] TaskCommentCreateDto request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new CreateTaskCommentCommand(request), cancellationToken);
        return Ok(new Response(data));
    }

    [HttpGet("public-details/{id:int}")]
    [AllowAnonymous]
    public async ValueTask<IActionResult> GetPublicById([FromRoute] int id, CancellationToken cancellationToken)
    {
        var filter = new TaskFilterModel { Id = id };

        var data = await mediator.Send(new GetTasksQuery(filter), cancellationToken);

        if (data == null)
            return NotFound(new Response("Task not found"));

        return Ok(new Response(data));
    }
}
