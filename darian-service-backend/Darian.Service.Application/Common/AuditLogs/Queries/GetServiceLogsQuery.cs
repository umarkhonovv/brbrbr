using Darian.Service.Application.DTOs.AuditLogs;
using Darian.Service.Application.DTOs.Services;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.AuditLogs.Queries;

public class GetServiceLogsQuery(int id) : IQuery<AuditLogsResponse<ServiceGetLines>>
{
    public int Id { get; set; } = id;
}