using Darian.Service.Api.Helpers;
using Darian.Service.Application.Common.Requests.Commands;
using Darian.Service.Application.Common.Requests.Queries;
using Darian.Service.Application.DTOs.Requests;
using Darian.Service.Application.Filter;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Darian.Service.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RequestDraftsController(
    IMediator mediator
    ) : Controller
{
    [HttpGet]
    public async ValueTask<IActionResult> Get([FromQuery] RequestDraftFilter filter, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new GetRequestDraftsQuery(filter), cancellationToken);
        return Ok(new Response(data));
    }

    [HttpPost]
    public async ValueTask<IActionResult> Post([FromBody] RequestDraftCreateDto request, CancellationToken cancellationToken)
    {
        var datat = await mediator.Send(new CreateRequestDraftCommand(request), cancellationToken);
        return Ok(new Response(datat));
    }

    [HttpPatch]
    public async ValueTask<IActionResult> Patch([FromBody] RequestDraftUpdateDto request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new UpdateRequestDraftCommand(request), cancellationToken);
        return Ok(new Response(data));
    }

    [HttpGet("statuses")]
    public async ValueTask<IActionResult> GetStatuses([FromQuery] GetRequestDraftStatusesQuery query, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(query, cancellationToken);
        return Ok(new Response(data));
    }

    [HttpPost("comments")]
    public async ValueTask<IActionResult> PostComment([FromBody] RequestDraftCommentCreateDto request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new CreateRequestDraftCommentCommand(request), cancellationToken);
        return Ok(new Response(data));
    }
}
