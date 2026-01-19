using System.IdentityModel.Tokens.Jwt;
using AutoMapper;
using Darian.Service.Api.Helpers;
using Darian.Service.Application.Common.Identity.Service;
using Darian.Service.Application.DTOs.Identity;
using Darian.Service.Domain.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Darian.Service.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService, IMapper mapper) : ControllerBase
{
    [HttpPost]
    public async ValueTask<IActionResult> SignIn([FromBody] SignInDetails signInDetails, CancellationToken cancellationToken)
        => Ok(new Response
        {
            Message = "Success",
            Code = 200,
            Data = await authService.SignInByCodeAsync(signInDetails, cancellationToken)
        });
    
    [Authorize]
    [HttpGet("me")]
    public async ValueTask<IActionResult> GetCurrentUser(CancellationToken cancellationToken)
    {
        var accessToken = Request.Headers.Authorization.ToString().Replace("Bearer ", "");
        var handler = new JwtSecurityTokenHandler();
        var token = handler.ReadJwtToken(accessToken);
        var employeeId = token.Claims.FirstOrDefault(claim => claim.Type == "EmployeeID")!.Value.ToString();

        var result = await authService.GetByEmployeeId(Convert.ToInt32(employeeId), cancellationToken);
        return Ok(new Response
        {
            Message = "Success",
            Code = 200,
            Data = mapper.Map<UserDto>(result)
        });
    }
}