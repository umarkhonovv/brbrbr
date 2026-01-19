using Darian.Service.Application.DTOs.AuditLogs;
using Darian.Service.Application.DTOs.Users;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.AuditLogs.Queries;

public class GetWorkerLogsQuery(int id) : IQuery<AuditLogsResponse<UserGetDto>>
{
    public int Id { get; set; } = id;
}