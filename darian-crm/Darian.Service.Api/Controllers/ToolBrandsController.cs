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
public class ToolBrandsController(
    IMediator mediator
    ) : ControllerBase
{
    [HttpGet]
    public async ValueTask<IActionResult> Get([FromQuery] ToolBrandFilterModel filter, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new GetToolBrandsQuery(filter), cancellationToken);
        return Ok(new Response(data));
    }

    [HttpPost]
    public async ValueTask<IActionResult> Post([FromBody] ToolBrandCreateDto request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new CreateToolBrandCommand(request), cancellationToken);
        return Ok(new Response(data));
    }

    [HttpPatch]
    public async ValueTask<IActionResult> Patch([FromBody] ToolBrandUpdateDto request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new UpdateToolBrandCommand(request), cancellationToken);
        return Ok(new Response(data));
    }
}