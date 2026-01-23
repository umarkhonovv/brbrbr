using Darian.Service.Application.DTOs.Auditables;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Commons.Branches.Queries;

public class GetBranchLogsQuery(int id) : IQuery<List<AuditLogDto>>
{
    public int Id { get; set; } = id;
}