using Darian.Service.Api.Helpers;
using Darian.Service.Application.Common.AuditLogs.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Darian.Service.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
[Authorize]
public class AuditLogsController(
    IMediator mediator
    ) : ControllerBase
{
    [HttpGet("bin-locations/{id:int}/logs")]
    public async ValueTask<IActionResult> GetBinLocation([FromRoute] int id, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new GetBinLocationLogsQuery(id), cancellationToken);
        return Ok(new Response(data));
    }

    [HttpGet("bin-location-cells/{id:int}/logs")]
    public async ValueTask<IActionResult> GetBinLocationCell([FromRoute] int id, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new GetBinLocationCellLogsQuery(id), cancellationToken);
        return Ok(new Response(data));
    }

    [HttpGet("branches/{id:int}/logs")]
    public async ValueTask<IActionResult> GetBranch([FromRoute] int id, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new GetBranchLogsQuery(id), cancellationToken);
        return Ok(new Response(data));
    }

    //[HttpGet("clients/{id:int}/logs")]
    //public async ValueTask<IActionResult> GetClient([FromRoute] int id, CancellationToken cancellationToken)
    //{
    //    var data = await mediator.Send(new GetClientLogsQuery(id), cancellationToken);
    //    return Ok(new Response(data));
    //}

    //[HttpGet("inventory-transfers/{id:int}/logs")]
    //public async ValueTask<IActionResult> GetInventoryTransfer([FromRoute] int id, CancellationToken cancellationToken)
    //{
    //    var data = await mediator.Send(new GetInventoryTransferLogsQuery(id), cancellationToken);
    //    return Ok(new Response(data));
    //}

    [HttpGet("items/{id:int}/logs")]
    public async ValueTask<IActionResult> GetItem([FromRoute] int id, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new GetItemLogsQuery(id), cancellationToken);
        return Ok(new Response(data));
    }

    [HttpGet("item-warehouses/{id:int}/logs")]
    public async ValueTask<IActionResult> GetItemWarehouse([FromRoute] int id, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new GetItemWarehouseLogsQuery(id), cancellationToken);
        return Ok(new Response(data));
    }

    //[HttpGet("purchase-delivery-notes/{id:int}/logs")]
    //public async ValueTask<IActionResult> GetPurchaseDeliveryNote([FromRoute] long id)
    //{
    //    throw new NotImplementedException();
    //}

    //[HttpGet("purchase-invoices/{id:int}/logs")]
    //public async ValueTask<IActionResult> GetPurchaseInvoice([FromRoute] long id)
    //{
    //    throw new NotImplementedException();
    //}

    //[HttpGet("purchase-orders/{id:int}/logs")]
    //public async ValueTask<IActionResult> GetPurchaseOrder([FromRoute] long id)
    //{
    //    throw new NotImplementedException();
    //}

    [HttpGet("requests/{id:int}/logs")]
    public async ValueTask<IActionResult> GetRequest([FromRoute] int id, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new GetRequestLogsQuery(id), cancellationToken);
        return Ok(new Response(data));
    }

    [HttpGet("services/{id:int}/logs")]
    public async ValueTask<IActionResult> GetService([FromRoute] int id, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new GetServiceLogsQuery(id), cancellationToken);
        return Ok(new Response(data));
    }


    [HttpGet("specifications/{id:int}/logs")]
    public async ValueTask<IActionResult> GetSpecification([FromRoute] int id, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new GetSpecificationLogsQuery(id), cancellationToken);
        return Ok(new Response(data));
    }

    [HttpGet("users/{id:int}/logs")]
    public async ValueTask<IActionResult> GetUser([FromRoute] int id, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new GetUserLogsQuery(id), cancellationToken);
        return Ok(new Response(data));
    }

    //[HttpGet("warehouses/{id:int}/logs")]
    //public async ValueTask<IActionResult> GetWarehouse([FromRoute] long id)
    //{
    //    throw new NotImplementedException();
    //}

    //[HttpGet("workers/{id:int}/logs")]
    //public async ValueTask<IActionResult> GetWorker([FromRoute] long id)
    //{
    //    throw new NotImplementedException();
    //}

    //[HttpGet("write-offs/{id:int}/logs")]
    //public async ValueTask<IActionResult> GetWriteOff([FromRoute] long id)
    //{
    //    throw new NotImplementedException();
    //}
}
