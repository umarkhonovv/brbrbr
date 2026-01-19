using Darian.Service.Api.Helpers;
using Darian.Service.Application.Common.Services.Commands;
using Darian.Service.Application.Common.Services.Queries;
using Darian.Service.Application.DTOs.Services;
using Darian.Service.Application.Filter;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Darian.Service.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ServicesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetServices([FromQuery] ServicesFilterModel servicesFilterModel, CancellationToken cancellationToken)
    {
        var query = new GetServicesQuery(servicesFilterModel);
        var result = await mediator.Send(query, cancellationToken);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = result
        });
    }
    
    [HttpPost]
    public async Task<IActionResult> CreateService([FromBody] ServiceCreateDto serviceCreateDto, CancellationToken cancellationToken)
    {
        var command = new CreateServiceCommand(serviceCreateDto);
        var createdService = await mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetServices), new { id = createdService.Id }, new Response()
        {
            Code = 201,
            Message = "Success",
            Data = createdService
        });
    }

    [HttpPatch]
    public async Task<IActionResult> UpdateService([FromBody] ServiceUpdateDto serviceUpdateDto, CancellationToken cancellationToken)
    {
        var command = new UpdateServiceCommand(serviceUpdateDto);
        var updatedService = await mediator.Send(command, cancellationToken);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = updatedService
        });
    }

    [HttpDelete("{id:int}")]
    public async ValueTask<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        var command = new DeleteServiceCommand(id);
        var data = await mediator.Send(command, cancellationToken);

        return Ok(new Response(data));
    }

    [HttpGet("groups")]
    public async Task<IActionResult> GetServiceGroups([FromQuery] GetServiceGroupsQuery request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(request, cancellationToken);
        return Ok(new Response(data));
    }

    [HttpPost("groups")]
    public async Task<IActionResult> PostServiceGroup([FromBody] CreateServiceGroupCommand request, CancellationToken cancellationToken)
    {
        var createdService = await mediator.Send(request, cancellationToken);
        return CreatedAtAction(nameof(GetServiceGroups), new { id = createdService.Id }, new Response()
        {
            Code = 201,
            Message = "Success",
            Data = createdService
        });
    }

    [HttpPatch("groups")]
    public async Task<IActionResult> PatchServiceGroup([FromBody] UpdateServiceGroupCommand request, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(request, cancellationToken);
        return Ok(new Response(data));
    }

    [HttpDelete("groups/{id:int}")]
    public async ValueTask<IActionResult> DeleteGroup([FromRoute] int id, CancellationToken cancellationToken)
    {
        var command = new DeleteServiceGroupCommand(id);
        await mediator.Send(command, cancellationToken);

        return Ok(new Response(null));
    }

    [HttpGet("types")]
    public async Task<IActionResult> GetServiceTypes(CancellationToken cancellationToken)
    {
        var query = new GetServiceTypesQuery();
        var result = await mediator.Send(query, cancellationToken);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = result
        });
    }
}