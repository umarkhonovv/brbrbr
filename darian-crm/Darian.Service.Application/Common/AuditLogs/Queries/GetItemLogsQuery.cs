using Darian.Service.Application.DTOs.AuditLogs;
using Darian.Service.Application.DTOs.Item;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.AuditLogs.Queries;

public class GetItemLogsQuery(int id) : IQuery<AuditLogsResponse<ItemsGetDto>>
{
    public int Id { get; set; } = id;
}