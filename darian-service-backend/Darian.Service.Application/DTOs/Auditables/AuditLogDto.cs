using Darian.Service.Application.DTOs.Users;

namespace Darian.Service.Application.DTOs.Auditables;

public class AuditLogDto
{
    public DateTimeOffset ModifiedTime { get; set; }
    public int ModifiedById { get; set; }
    public UserGetDto ModifiedBy { get; set; } = default!;

    public int EntityId { get; set; }
    public string EntityType { get; set; } = default!;

    public string OldValueJson { get; set; } = string.Empty;
    public string NewValueJson { get; set; } = string.Empty;
}