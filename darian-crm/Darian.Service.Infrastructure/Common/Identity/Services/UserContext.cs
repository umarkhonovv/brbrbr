using Darian.Service.Domain.Identity;
using Darian.Service.Domain.Settings;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace Darian.Service.Infrastructure.Common.Identity.Services;

public class UserContext : IUserContext
{
    public UserContext(IOptions<SystemSettings> options, IHttpContextAccessor httpContextAccessor)
    {
        var id = httpContextAccessor?.HttpContext?.User?.FindFirst("EmployeeId")?.Value;
        UserId = id is not null ? int.Parse(id) : null;
        SystemId = options.Value.Id;
    }

    public int SystemId { get; set; }

    public int? UserId { get; set; }

    public int GetRequiredUserId()
    {
        return UserId is not null ? UserId.Value : SystemId;
    }
}