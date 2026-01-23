using Darian.Service.Api.Helpers;
using Darian.Service.Application.Common.Regions.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Darian.Service.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class RegionsController(IMediator mediator) : ControllerBase
{
    [HttpGet("regions")]
    public async Task<IActionResult> GetRegions([FromQuery] string? name, CancellationToken cancellationToken)
    {
        // Placeholder for actual query logic
        var query = new GetRegionsQuery(name);
        var result = await mediator.Send(query, cancellationToken);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = result
        });
    }
    
    [HttpGet("districts")]
    public async Task<IActionResult> GetDistricts([FromQuery] int regionId, string? name, CancellationToken cancellationToken)
    {
        // Placeholder for actual query logic
        var query = new GetDistrictsQuery(regionId, name);
        var result = await mediator.Send(query, cancellationToken);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = result
        });
    }
    
    [HttpGet("villages")]
    public async Task<IActionResult> GetVillages([FromQuery] int districtId, string? name, CancellationToken cancellationToken)
    {
        // Placeholder for actual query logic
        var query = new GetVillagesQuery(districtId, name);
        var result = await mediator.Send(query, cancellationToken);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = result
        });
    }
    
    
}