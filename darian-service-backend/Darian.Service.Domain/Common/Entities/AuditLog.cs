using Darian.Service.Domain.Entities.Users;

namespace Darian.Service.Domain.Common.Entities;

public class AuditLog : Entity
{
    public int ModifiedById { get; set; }
    public User ModifiedBy { get; set; } = default!;

    public DateTimeOffset ModifiedTime { get; set; } = DateTimeOffset.Now;

    public int EntityId { get; set; }
    public string EntityType { get; set; } = default!;

    public string OldValueJson { get; set; } = string.Empty;
    public string NewValueJson { get; set; } = string.Empty;
}