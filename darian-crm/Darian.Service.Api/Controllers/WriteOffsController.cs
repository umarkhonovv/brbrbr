using Darian.Service.Api.Helpers;
using Darian.Service.Application.Common.WriteOffs.Commands;
using Darian.Service.Application.Common.WriteOffs.Queries;
using Darian.Service.Application.DTOs.Workers;
using Darian.Service.Application.DTOs.WriteOffs;
using Darian.Service.Application.Filter;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Darian.Service.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WriteOffsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAsync([FromQuery] WriteOffsFilterModel writeOffsFilterModel, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetWriteOffsQuery(writeOffsFilterModel), cancellationToken);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = result
        });
    }

    [HttpPost]
    public async Task<IActionResult> PostAsync([FromBody] WriteOffCreateDto writeOffDto, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateWriteOffCommand(writeOffDto), cancellationToken);
        return Ok(new Response
        {
            Code = 201,
            Message = "Created",
            Data = result
        });
    }
    
    [HttpPatch]
    public async Task<IActionResult> PatchAsync([FromBody] WriteOffUpdateDto writeOffUpdateDto, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new UpdateWriteOffCommand(writeOffUpdateDto), cancellationToken);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = result
        });
    }

    [HttpDelete("{id:int}")]
    public async ValueTask<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new DeleteWriteOffCommand(id), cancellationToken);
        return Ok(new Response(data));
    }
    
    [HttpGet("status")]
    public async Task<IActionResult> GetWriteOffStatusesAsync(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetWriteOffStatusesQuery(), cancellationToken);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = result
        });
    }
    
    [HttpGet("reasons")]
    public async Task<IActionResult> GetWriteOffReasonsAsync(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetWriteOffReasonsQuery(), cancellationToken);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = result
        });
    }

    [HttpPost("reasons")]
    public async Task<IActionResult> PostWriteOffReasonAsync([FromBody] WriteOffReasonCreateDto writeOffReasonCreateDto,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateWriteOffReasonCommand(writeOffReasonCreateDto), cancellationToken);
        return Ok(new Response
        {
            Code = 201,
            Message = "Created",
            Data = result
        });
    }
}