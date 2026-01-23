using Darian.Service.Application.DTOs.Users;

namespace Darian.Service.Application.DTOs.AuditLogs;

public class AuditableGetDto
{
    public int Id { get; set; }

    public DateTimeOffset CreatedTime { get; set; }
    public int? CreatedById { get; set; }
    public UserGetDto? CreatedBy { get; set; }

    public DateTimeOffset? ModifiedTime { get; set; }
    public int? ModifiedById { get; set; }
    public UserGetDto? ModifiedBy { get; set; }

    public bool IsCanceled { get; set; }
    public DateTimeOffset? CanceledTime { get; set; }
    public int? CanceledById { get; set; }
    public UserGetDto? CanceledBy { get; set; }
}