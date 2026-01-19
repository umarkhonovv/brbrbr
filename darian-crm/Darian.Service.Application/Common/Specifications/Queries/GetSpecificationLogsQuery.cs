using Darian.Service.Application.DTOs.Auditables;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Specifications.Queries;

public class GetSpecificationLogsQuery(int id) : IQuery<List<AuditLogDto>>
{
    public int Id { get; set; } = id;
}