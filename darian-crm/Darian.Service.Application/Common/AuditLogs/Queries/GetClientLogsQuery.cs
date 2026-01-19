using Darian.Service.Application.DTOs.AuditLogs;
using Darian.Service.Application.DTOs.Clients;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.AuditLogs.Queries;

public class GetClientLogsQuery(int id) : IQuery<AuditLogsResponse<ClientGetLines>>
{
    public int Id { get; set; } = id;
}