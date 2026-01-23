using Darian.Service.Api.Helpers;
using Darian.Service.Application.Common.CashTransactions.Queries;
using Darian.Service.Application.Filter;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Darian.Service.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CashAccountTransactionsController(
    IMediator mediator
    ) : ControllerBase
{
    [HttpGet]
    public async ValueTask<IActionResult> Get([FromQuery] CashAccountTransactionFilterModel filter, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new GetCashAccountTransactionsQuery(filter), cancellationToken);
        return Ok(new Response(data));
    }
}
