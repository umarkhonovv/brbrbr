using Darian.Service.Domain.Common.Entities;

namespace Darian.Service.Domain.Identity;

public class AccessToken : Entity
{
    public Guid Id { get; set; }

    public string EmployeeCode { get; set; }

    public string Token { get; set; } = default!;

    public DateTime ExpiryTime { get; set; }

    public bool IsRevoked { get; set; }
}