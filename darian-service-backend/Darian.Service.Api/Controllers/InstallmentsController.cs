using Darian.Service.Api.Helpers;
using Darian.Service.Application.Common.Installments.Commands;
using Darian.Service.Application.Common.Installments.Queries;
using Darian.Service.Application.DTOs.Installments;
using Darian.Service.Application.Filter;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Darian.Service.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class InstallmentsController(
    IMediator mediator
    ) : ControllerBase
{
    [HttpGet]
    public async ValueTask<IActionResult> Get([FromQuery] InstallmentFilter filter, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new GetInstallmentsQuery(filter), cancellationToken);

        return Ok(new Response(data));
    }

    [HttpPost]
    public async ValueTask<IActionResult> Create([FromBody] InstallmentCreateDto request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new CreateInstallmentCommand(request), cancellationToken);
        return Ok(new Response(data));
    }

    [HttpPatch]
    public async ValueTask<IActionResult> Update([FromBody] InstallmentUpdateDto request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new UpdateInstallmentCommand(request), cancellationToken);
        return Ok(new Response(data));
    }
}
