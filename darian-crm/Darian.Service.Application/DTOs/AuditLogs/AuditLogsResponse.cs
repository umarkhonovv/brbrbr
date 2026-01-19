namespace Darian.Service.Application.DTOs.AuditLogs;

public class AuditLogsResponse<TEntity>
{
    public AuditableGetDto Auditable { get; set; } = default!;

    public ICollection<AuditLogGetDto<TEntity>> AuditLogs { get; set; } = [];
}