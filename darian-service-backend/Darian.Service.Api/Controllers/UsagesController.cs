using Darian.Service.Api.Helpers;
using Darian.Service.Application.Common.Usages.Commands;
using Darian.Service.Application.Common.Usages.Queries;
using Darian.Service.Application.DTOs.Usages;
using Darian.Service.Application.Filter;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Darian.Service.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsagesController(IMediator mediator) : ControllerBase
{

    [HttpGet]
    public async Task<IActionResult> GetUsages([FromQuery] UsagesFilterModel filterModel)
    {
        var query = new GetUsagesQuery(filterModel);
        var usages = await mediator.Send(query);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = usages
        });
    }
    
    [HttpPost]
    public async Task<IActionResult> CreateUsage([FromBody] UsageCreateDto usageCreateDto)
    {
        var command = new CreateUsageCommand(usageCreateDto);
        var usage = await mediator.Send(command);
        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = usage
        });
    }
}