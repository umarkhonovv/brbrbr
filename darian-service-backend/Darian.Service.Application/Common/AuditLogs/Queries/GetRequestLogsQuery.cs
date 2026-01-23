using Darian.Service.Application.DTOs.AuditLogs;
using Darian.Service.Application.DTOs.Requests;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.AuditLogs.Queries;

public class GetRequestLogsQuery(int id) : IQuery<AuditLogsResponse<RequestGetDto>>
{
    public int Id { get; set; } = id;
}