using Darian.Service.Application.DTOs.Auditables;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Clients.Queries;

public class GetClientLogsQuery(int id) : IQuery<List<AuditLogDto>>
{
    public int Id { get; set; } = id;
}
