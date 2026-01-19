using Darian.Service.Api.Helpers;
using Darian.Service.Application.Common.CashAccounts.Commands;
using Darian.Service.Application.Common.CashAccounts.Queries;
using Darian.Service.Application.DTOs.CashAccounts;
using Darian.Service.Application.Filter;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Darian.Service.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CashAccountsController(
    IMediator mediator
    ) : ControllerBase
{
    [HttpGet]
    public async ValueTask<IActionResult> Get([FromQuery] CashAccountFilter filter, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new GetCashAccountsQuery(filter), cancellationToken);
        return Ok(new Response(data));
    }

    [HttpPost]
    public async ValueTask<IActionResult> Post([FromBody] CashAccountCreateDto request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new CreateCashAccountCommand(request), cancellationToken);
        return Ok(new Response(data));
    }

    [HttpPatch]
    public async ValueTask<IActionResult> Post([FromBody] CashAccountUpdateDto request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new UpdateCashAccountCommand(request), cancellationToken);
        return Ok(new Response(data));
    }
}