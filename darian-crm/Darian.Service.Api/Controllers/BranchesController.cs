using Darian.Service.Api.Helpers;
using Darian.Service.Application.Common.Commons.Branches.Commands;
using Darian.Service.Application.Common.Commons.Branches.Queries;
using Darian.Service.Application.DTOs.Branches;
using Darian.Service.Application.Filter;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Darian.Service.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]

public class BranchesController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id:int}/logs")]
    public async Task<IActionResult> GetHistories([FromRoute] int id, CancellationToken cancellationToken)
    {
        var query = new GetBranchLogsQuery(id);
        var data = await mediator.Send(query, cancellationToken);

        return Ok(new Response(data));
    }

    [HttpGet]
    public async Task<IActionResult> GetBranches([FromQuery] BranchesFilterModel filterModel, CancellationToken cancellationToken)
    {
        var query = new GetBranchesQuery(filterModel);
        var result = await mediator.Send(query, cancellationToken);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = result
        });
    }

    [HttpPost]
    public async Task<IActionResult> CreateBranch([FromBody] BranchCreateDto branchCreateDto, CancellationToken cancellationToken)
    {
        var command = new CreateBranchCommand(branchCreateDto);
        var result = await mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetBranches), new { id = result.Id }, new Response()
        {
            Code = 201,
            Message = "Success",
            Data = result
        });
    }

    [HttpPatch]
    public async Task<IActionResult> UpdateBranch([FromBody] BranchUpdateDto branchUpdateDto, CancellationToken cancellationToken)
    {
        var command = new UpdateBranchCommand(branchUpdateDto);
        var result = await mediator.Send(command, cancellationToken);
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
        var command = new DeleteBranchCommand(id);
        var data = await mediator.Send(command, cancellationToken);

        return Ok(new Response(data));
    }
}