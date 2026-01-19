using Darian.Service.Application.DTOs.AuditLogs;
using Darian.Service.Application.DTOs.Warehouses;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.AuditLogs.Queries;

public class GetBinLocationLogsQuery(int id) : IQuery<AuditLogsResponse<BinLocationGetDto>>
{
    public int Id { get; set; } = id;
}