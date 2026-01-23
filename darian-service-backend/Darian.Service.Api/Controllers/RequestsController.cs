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
[Authorize]
[Route("api/[controller]")]
public class RequestsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetRequests([FromQuery] RequestsFilterModel filter, CancellationToken cancellationToken)
    {
        var query = new GetRequestsQuery(filter);
        var result = await mediator.Send(query, cancellationToken);
        return Ok(new Response
        {
            Code = 200, 
            Message = "Success",
            Data = result
        });
    }
    
    [HttpGet("cards")]
    public async Task<IActionResult> GetRequestCards([FromQuery] RequestsFilterModel filter, CancellationToken cancellationToken)
    {
        var query = new GetRequestsByCardQuery(filter);
        var result = await mediator.Send(query, cancellationToken);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = result
        });
    }

    [HttpPost]
    public async Task<IActionResult> CreateRequest([FromBody] RequestCreateDto requestCreateDto, CancellationToken cancellationToken)
    {
        var command = new CreateRequestCommand(requestCreateDto);
        var result = await mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetRequests), new { id = result.request.Id }, new Response()
        {
            Code = 201,
            Message = "Success",
            Data = new { Warning = result.warning, Request = result.request },
        });
    }

    [HttpPatch]
    public async Task<IActionResult> UpdateRequest([FromBody] RequestUpdateDto requestUpdateDto, CancellationToken cancellationToken)
    {
        var command = new UpdateRequestCommand(requestUpdateDto);
        var result = await mediator.Send(command, cancellationToken);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = new { Warning = result.warning, Request = result.Item1 },
        });
    }
    
    [HttpGet("statuses")]
    public async Task<IActionResult> GetRequestStatuses(CancellationToken cancellationToken)
    {
        var query = new GetRequestStatusesQuery();
        var result = await mediator.Send(query, cancellationToken);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = result
        });
    }
    
    [HttpGet("types")]
    public async Task<IActionResult> GetRequestTypes(CancellationToken cancellationToken)
    {
        var query = new GetRequestTypesQuery();
        var result = await mediator.Send(query, cancellationToken);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = result
        });
    }

    [HttpDelete("{id:int}")]
    public async ValueTask<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var command = new DeleteRequestCommand(id);
        var data = await mediator.Send(command, cancellationToken);
        return Ok(new Response(data));
    }
    
    [HttpPost("update-status")]
    public async Task<IActionResult> UpdateRequestStatus([FromBody] UpdateRequestStatusDto updateRequestStatusDto, CancellationToken cancellationToken)
    {
        var command = new UpdateRequestStatusCommand(updateRequestStatusDto);
        var result = await mediator.Send(command, cancellationToken);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = result
        });
    }

    [HttpGet("public-details/{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetPublicRequestById([FromRoute] int id, CancellationToken cancellationToken)
    {
        var filter = new RequestsFilterModel { Id = id };

        var query = new GetRequestsQuery(filter);
        var result = await mediator.Send(query, cancellationToken);

        if (result == null)
        {
            return NotFound(new Response
            {
                Code = 404,
                Message = "Request not found"
            });
        }

        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = result
        });
    }
}