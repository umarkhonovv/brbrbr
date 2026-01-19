using Darian.Service.Domain.Common.Entities;

namespace Darian.Service.Domain.Identity;

public class UserDevice : Entity
{
    public string DeviceId { get; set; }

    public string Token { get; set; }

    public int? SalesPersonCode { get; set; }

    public long EmployeeId { get; set; }

    public string? JobTitle { get; set; }
}