using Darian.Service.Application.DTOs.AuditLogs;
using Darian.Service.Application.DTOs.InventoryTransfers;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.AuditLogs.Queries;

public class GetInventoryTransferLogsQuery(int id) : IQuery<AuditLogsResponse<InventoryTransferGetDto>>
{
    public int Id { get; set; } = id;
}