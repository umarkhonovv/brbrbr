using Darian.Service.Application.DTOs.AuditLogs;
using Darian.Service.Application.DTOs.Branches;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.AuditLogs.Queries;

public class GetBranchLogsQuery(int id) : IQuery<AuditLogsResponse<BranchLines>>
{
    public int Id { get; set; } = id;
}