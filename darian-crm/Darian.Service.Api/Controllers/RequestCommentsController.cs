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
public class RequestCommentsController(
    IMediator mediator
    ) : ControllerBase
{
    [HttpGet]
    public async ValueTask<IActionResult> Get([FromQuery] RequestCommentFilter filter, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new GetRequestCommentsQuery(filter), cancellationToken);
        return Ok(new Response(data));
    }

    [HttpPost]
    public async ValueTask<IActionResult> Get([FromBody] RequestCommentCreateDto request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new CreateRequestCommentCommand(request), cancellationToken);
        return Ok(new Response(data));
    }
}
