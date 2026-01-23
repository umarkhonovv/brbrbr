using Darian.Service.Api.Helpers;
using Darian.Service.Application.Common.Statistics;
using Darian.Service.Application.Common.Statistics.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Darian.Service.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StatisticsController(
    IMediator mediator,
    IStatisticsService statisticsService
    ) : ControllerBase
{
    [HttpGet("worker")]
    public async Task<IActionResult> GetWorkerStatisticsAsync([FromQuery] GetWorkerStatisticsQuery query, CancellationToken cancellationToken)
    {
        var result = await statisticsService.GetWorkerStatAsync(query, cancellationToken);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = result
        });
    }

    [HttpGet("user")]
    public async Task<IActionResult> GetUserStatisticsAsync([FromQuery] GetUserStatisticsQuery request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(request, cancellationToken);
        return Ok(new Response(data));
    }

    [HttpGet("requests")]
    public async ValueTask<IActionResult> GetRequests([FromQuery] GetRequestStatisticsQuery request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(request, cancellationToken);
        return Ok(new Response(data));
    }

    [HttpGet("requests/branches/")]
    public async ValueTask<IActionResult> GetRequests([FromQuery] GetRequestStatisticsByBranchesQuery request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(request, cancellationToken);
        return Ok(new Response(data));
    }

    //requests/items -- GetItemRequestsQuery

    [HttpGet("requests/items/")]
    public async ValueTask<IActionResult> GetRequestsByItems([FromQuery] GetRequestStatisticsByItemQuery request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(request, cancellationToken);
        return Ok(new Response(data));
    }

    [HttpGet("requests/universal-items/")]
    public async ValueTask<IActionResult> GetRequestsByUniversalItems([FromQuery] GetRequestStatisticsByUniversalItemQuery request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(request, cancellationToken);
        return Ok(new Response(data));
    }

    [HttpGet("requests/workers/")]
    public async ValueTask<IActionResult> GetRequestsByWorkers([FromQuery] GetRequestStatisticsByWorkerQuery request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(request, cancellationToken);
        return Ok(new Response(data));
    }

    [HttpGet("requests/brands/")]
    public async ValueTask<IActionResult> GetRequestsByBrands([FromQuery] GetRequestStatisticsByBrandQuery request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(request, cancellationToken);
        return Ok(new Response(data));
    }

    [HttpGet("write-offs")]
    public async ValueTask<IActionResult> GetWriteOffs([FromQuery] GetWriteOffStatisticsQuery request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(request, cancellationToken);
        return Ok(new Response(data));
    }

    [HttpGet("write-offs/reasons/")]
    public async ValueTask<IActionResult> GetWriteOffsByReason([FromQuery] GetWriteOffStatisticsByReasonQuery request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(request, cancellationToken);
        return Ok(new Response(data));
    }

    [HttpGet("write-offs/items/")]
    public async ValueTask<IActionResult> GetWriteOffsByReason([FromQuery] GetWriteOffStatisticsByItemQuery request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(request, cancellationToken);
        return Ok(new Response(data));
    }

    [HttpGet("installment/worker")]
    public async ValueTask<IActionResult> GetInstallmentByWorker([FromQuery] GetInstallmentStatisticsByWorkerQuery request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(request, cancellationToken);
        return Ok(new Response(data));
    }

    [HttpGet("invoice/items")]
    public async ValueTask<IActionResult> GetInvoiceByItem([FromQuery] GetInvoiceStatisticsByItemQuery request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(request, cancellationToken);
        return Ok(new Response(data));
    }

    [HttpGet("invoice/services")]
    public async ValueTask<IActionResult> GetServicesByItem([FromQuery] GetServicesStatisticsByItemQuery request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(request, cancellationToken);
        return Ok(new Response(data));
    }
}