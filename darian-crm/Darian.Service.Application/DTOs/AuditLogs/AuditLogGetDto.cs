using Darian.Service.Application.DTOs.Users;

namespace Darian.Service.Application.DTOs.AuditLogs;

public class AuditLogGetDto<TEntity>
{
    public int Id { get; set; }

    public int ModifiedById { get; set; }
    public UserGetDto ModifiedBy { get; set; } = default!;

    public DateTimeOffset ModifiedTime { get; set; } = DateTimeOffset.Now;

    public int EntityId { get; set; }
    public string EntityType { get; set; } = default!;

    public TEntity? OldValue { get; set; }
    public TEntity? NewValue { get; set; }
}