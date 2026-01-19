using AutoMapper;
using Darian.Service.Api.Helpers;
using Darian.Service.Application.Common.Suppliers.Commands;
using Darian.Service.Application.Common.Suppliers.Queries;
using Darian.Service.Application.DTOs.Suppliers;
using Darian.Service.Application.Filter;
using Darian.Service.Persistence.DataContexts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Darian.Service.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class SuppliersController(
    IMediator mediator
    ) : ControllerBase
{
    [HttpGet]
    public async ValueTask<IActionResult> Get([FromQuery] SupplierFilterModel filter, CancellationToken cancellationToken)
    {
        var suppliers = await mediator.Send(new GetSuppliersQuery(filter), cancellationToken);
        return Ok(new Response(suppliers));
    }

    [HttpPost]
    public async ValueTask<IActionResult> Post([FromBody] SupplierCreateDto request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new CreateSupplierCommand(request), cancellationToken);
        return Ok(new Response(data));
    }

    [HttpPut]
    public async ValueTask<IActionResult> Put([FromBody] SupplierUpdateDto request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new UpdateSupplierCommand(request), cancellationToken);
        return Ok(new Response(data));
    }

    [HttpDelete("{id:int}")]
    public async ValueTask<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteSupplierCommand(id), cancellationToken);
        return Ok(new Response());
    }
}