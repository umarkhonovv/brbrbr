using Darian.Service.Api.Helpers;
using Darian.Service.Application.Common.Users.Commands;
using Darian.Service.Application.Common.Users.Queries;
using Darian.Service.Application.DTOs.Users;
using Darian.Service.Application.Filter;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Darian.Service.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]

public class UsersController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetUsers([FromQuery] UsersFilterModel filterModel, CancellationToken cancellationToken)
    {
        var query = new GetUsersQuery(filterModel);
        var result = await mediator.Send(query, cancellationToken);

        return Ok(new Response()
        {
            Code = 200,
            Message = "Success",
            Data = result
        });
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] UserCreateDto userCreateDto, CancellationToken cancellationToken)
    {
        // Assume there's a command for creating a user
        var command = new CreateUserCommand(userCreateDto);
        var result = await mediator.Send(command, cancellationToken);

        return CreatedAtAction(nameof(GetUsers), new { id = result.Id }, new Response()
        {
            Code = 201,
            Message = "Success",
            Data = result
        });
    }

    [HttpPatch]
    public async Task<IActionResult> UpdateUser([FromBody] UserUpdateDto userUpdateDto, CancellationToken cancellationToken)
    {
        // Assume there's a command for updating a user
        var command = new UpdateUserCommand(userUpdateDto);
        var result = await mediator.Send(command, cancellationToken);

        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = result
        });
    }

    [HttpGet("roles")]
    public async Task<IActionResult> GetUserRoles(CancellationToken cancellationToken)
    {
        // Assume there's a query for getting user roles
        var query = new GetUserRolesQuery();
        var result = await mediator.Send(query, cancellationToken);

        return Ok(new Response
        {
            Code = 200,
            Message = "Success",
            Data = result
        });
    }

    [HttpGet("statuses")]
    public async Task<IActionResult> GetUserStatuses(CancellationToken cancellationToken)
    {
        // Assume there's a query for getting user statuses
        var query = new GetUserStatusQuery();
        var result = await mediator.Send(query, cancellationToken);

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
        var command = new DeleteUserCommand(id);
        var data = await mediator.Send(command, cancellationToken);

        return Ok(new Response(data));
    }
}
