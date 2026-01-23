using Darian.Service.Application.Common.AuditLogs.Queries;
using Darian.Service.Application.DTOs.AuditLogs;
using Darian.Service.Application.DTOs.Users;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Infrastructure.Common.AuditLogs.QueryHandlers;

public class GetWorkerLogsQueryHandler : IQueryHandler<GetWorkerLogsQuery, AuditLogsResponse<UserGetDto>>
{
    public Task<AuditLogsResponse<UserGetDto>> Handle(GetWorkerLogsQuery request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}