using Darian.Service.Api.Helpers;
using Darian.Service.Application.Common.Clients.Commands;
using Darian.Service.Application.Common.Clients.Queries;
using Darian.Service.Application.DTOs.Clients;
using Darian.Service.Application.Filter;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Darian.Service.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ClientsController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id:int}/logs")]
    public async Task<IActionResult> GetLogs([FromRoute] int id, CancellationToken cancellationToken)
    {
        var query = new GetClientLogsQuery(id);
        var data = await mediator.Send(query, cancellationToken);

        return Ok(new Response(data));
    }

    [HttpGet]
    public async Task<IActionResult> GetAllClients([FromQuery] ClientsFilterModel filterModel, CancellationToken cancellationToken)
    {
        var clients = await mediator.Send(new GetClientsQuery(filterModel), cancellationToken);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = clients
        });
    }

    [HttpPost]
    public async Task<IActionResult> CreateClient([FromBody] ClientCreateDto dto, CancellationToken cancellationToken)
    {
        var createdClient = await mediator.Send(new CreateClientCommand(dto), cancellationToken);
        return Ok(new Response
        {
            Code = 201,
            Message = "Success",
            Data = createdClient
        });
    }
    
    [HttpPatch]
    public async Task<IActionResult> UpdateClient([FromBody] ClientUpdateDto dto, CancellationToken cancellationToken)
    {
        var updatedClient = await mediator.Send(new UpdateClientCommand(dto), cancellationToken);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = updatedClient
        });
    }
    
    [HttpGet("groups")]
    public async Task<IActionResult> GetClientGroups(CancellationToken cancellationToken)
    {
        var clientGroups = await mediator.Send(new GetClientGroupsQuery(), cancellationToken);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = clientGroups
        });
    }

    [HttpDelete("{id:int}")]
    public async ValueTask<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        var command = new DeleteClientCommand(id);
        var data = await mediator.Send(command, cancellationToken);

        return Ok(new Response(data));
    }
}