using Darian.Service.Application.Common.Invoices.Commands;
using Darian.Service.Application.Common.Invoices.Queries;
using Darian.Service.Application.Common.Invoices.Services;
using Darian.Service.Application.DTOs.Invoices;
using Darian.Service.Application.Filter;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Darian.Service.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class InvoicesController(
    IMediator mediator,
    IInvoiceStatusService statusService
    ) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetInvoices([FromQuery] InvoiceFilterModel filter, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetInvoicesQuery(filter), cancellationToken);
        return Ok(new Helpers.Response
        {
            Code = 200,
            Message = "success",
            Data = result
        });
    }
    
    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromBody] InvoiceCreateDto invoice, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateInvoiceCommand(invoice), cancellationToken);
        return Ok(new Helpers.Response
        {
            Code = 200,
            Message = "success",
            Data = new { warning = result.warning, invoice = result.invoice }
        });
    }
    
    [HttpPatch]
    public async Task<IActionResult> UpdateAsync([FromBody] InvoiceUpdateDto invoice, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new UpdateInvoiceCommand(invoice), cancellationToken);
        return Ok(new Helpers.Response
        {
            Code = 200,
            Message = "success",
            Data = new { warning = result.warning, invoice = result.invoice }
        });
    }
    
    [HttpDelete]
    public async Task<IActionResult> DeleteAsync([FromQuery] int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DeleteInvoiceCommand(id), cancellationToken);
        return Ok(new Helpers.Response
        {
            Code = 200,
            Message = "success",
            Data = result
        });
    }

    [HttpGet("statuses")]
    public async Task<IActionResult> GetInvoiceStatuses(CancellationToken cancellationToken)
    {
        var result = await statusService.GetAsync(cancellationToken: cancellationToken);
        return Ok(new Helpers.Response
        {
            Code = 200,
            Message = "success",
            Data = result
        });
    }
}