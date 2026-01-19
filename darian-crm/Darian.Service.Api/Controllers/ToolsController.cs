using Darian.Service.Api.Helpers;
using Darian.Service.Application.Common.Tools.Commands;
using Darian.Service.Application.Common.Tools.Queries;
using Darian.Service.Application.DTOs.Tools;
using Darian.Service.Application.Filter;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Darian.Service.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ToolsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async ValueTask<IActionResult> Get([FromQuery] ToolFilterModel filter, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new GetToolsQuery(filter), cancellationToken);
        return Ok(new Response(data));
    }

    [HttpPost]
    public async ValueTask<IActionResult> Post([FromBody] ToolCreateDto request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new CreateToolCommand(request), cancellationToken);
        return Ok(new Response(data));
    }

    [HttpPatch]
    public async ValueTask<IActionResult> Patch([FromBody] ToolUpdateDto request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new UpdateToolCommand(request), cancellationToken);
        return Ok(new Response(data));
    }

    [HttpGet("lines")]
    public async ValueTask<IActionResult> GetLine([FromQuery] ToolLineFilterModel filter, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new GetToolLinesQuery(filter), cancellationToken);
        return Ok(new Response(data));
    }

    [HttpPost("lines")]
    public async ValueTask<IActionResult> PostLine([FromBody] ToolLineCreateDto request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new CreateToolLineCommand(request), cancellationToken);
        return Ok(new Response(data));
    }

    [HttpPatch("lines")]
    public async ValueTask<IActionResult> PatchLine([FromBody] ToolLineUpdateDto request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new UpdateToolLineCommand(request), cancellationToken);
        return Ok(new Response(data));
    }
}