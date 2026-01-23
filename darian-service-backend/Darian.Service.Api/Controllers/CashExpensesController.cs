using Darian.Service.Api.Helpers;
using Darian.Service.Application.Common.CashExpenses.Commands;
using Darian.Service.Application.Common.CashExpenses.Queries;
using Darian.Service.Application.DTOs.CashExpenses;
using Darian.Service.Application.Filter;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Darian.Service.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CashExpensesController(
    IMediator mediator
    ) : ControllerBase
{
    [HttpGet]
    public async ValueTask<IActionResult> Get([FromQuery] CashExpenseFilter filter, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new GetCashExpensesQuery(filter), cancellationToken);
        return Ok(new Response(data));
    }

    //[HttpPost]
    //public async ValueTask<IActionResult> Post([FromBody] CashExpenseCreateDto request, CancellationToken cancellationToken)
    //{
    //    var data = await mediator.Send(new CreateCashExpenseCommand(request), cancellationToken);
    //    return Ok(new Response(data));
    //}

    [HttpPatch]
    public async ValueTask<IActionResult> Patch([FromBody] CashExpenseBalanceUpdateDto request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new UpdateCashExpenseBalanceCommand(request), cancellationToken);
        return Ok(new Response(data));
    }

    //[HttpGet("line")]
    //public async ValueTask<IActionResult> GetLines([FromQuery] CashExpenseLineFilter filter, CancellationToken cancellationToken)
    //{
    //    var data = await mediator.Send(new GetCashExpenseLinesQuery(filter), cancellationToken);
    //    return Ok(new Response(data));
    //}

    [HttpPost("line")]
    public async ValueTask<IActionResult> PostLine([FromBody] IEnumerable<CashExpenseLineCreateDto> request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new CreateCashExpenseLineCommand(request), cancellationToken);
        return Ok(new Response(data));
    }

    //[HttpPatch("line")]
    //public async ValueTask<IActionResult> PatchLine([FromBody] IEnumerable<CashExpenseLineUpdateDto> request, CancellationToken cancellationToken)
    //{
    //    var data = await mediator.Send(new UpdateCashExpenseLineCommand(request), cancellationToken);
    //    return Ok(new Response(data));
    //}
}