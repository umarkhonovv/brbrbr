using Darian.Service.Api.Helpers;
using Darian.Service.Application.Common.Specifications.Commands;
using Darian.Service.Application.Common.Specifications.Queries;
using Darian.Service.Application.DTOs.Specifications;
using Darian.Service.Application.Filter;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Darian.Service.Api.Controllers;
[Route("api/[controller]")]
[Authorize]
[ApiController]
public class SpecificationsController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id:int}/logs")]
    public async ValueTask<IActionResult> GetHistory([FromRoute] int id, CancellationToken cancellationToken)
    {
        var query = new GetSpecificationLogsQuery(id);
        var data = await mediator.Send(query, cancellationToken);

        return Ok(new Response(data));
    }

    [HttpGet]
    public async ValueTask<IActionResult> Get([FromQuery] SpecificationFilterModel filterModel, CancellationToken cancellationToken)
    {
        var query = new GetSpecificationQuery(filterModel);
        var data = await mediator.Send(query, cancellationToken);

        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = data
        });
    }

    [HttpPost]
    public async ValueTask<IActionResult> Post([FromBody] SpecificationCreateDto createDto, CancellationToken cancellationToken)
    {
        var command = new CreateSpecificationCommand(createDto);
        var data = await mediator.Send(command, cancellationToken);

        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = data
        });
    }

    [HttpPatch]
    public async ValueTask<IActionResult> Put([FromBody] SpecificationUpdateDto updateDto, CancellationToken cancellationToken)
    {
        var command = new UpdateSpecificationCommand(updateDto);
        var data = await mediator.Send(command, cancellationToken);

        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = data
        });
    }

    [HttpDelete("{id:int}")]
    public async ValueTask<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        var command = new DeleteSpecificationCommand(id);
        var data = await mediator.Send(command, cancellationToken);

        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = data
        });
    }
}