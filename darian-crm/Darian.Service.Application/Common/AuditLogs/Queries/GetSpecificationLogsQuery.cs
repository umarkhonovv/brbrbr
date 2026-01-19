using Darian.Service.Application.DTOs.AuditLogs;
using Darian.Service.Application.DTOs.Specifications;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.AuditLogs.Queries;

public class GetSpecificationLogsQuery(int id) : IQuery<AuditLogsResponse<SpecificationGetDto>>
{
    public int Id { get; set; } = id;
}