using AutoMapper;
using Darian.Service.Application.Common.AuditLogs.Queries;
using Darian.Service.Application.DTOs.AuditLogs;
using Darian.Service.Application.DTOs.Requests;
using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Entities.Requests;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.AuditLogs.QueryHandlers;

public class GetRequestLogsQueryHandler(
    IMapper mapper,
    ApplicationDbContext dbContext
    ) : IQueryHandler<GetRequestLogsQuery, AuditLogsResponse<RequestGetDto>>
{
    public async Task<AuditLogsResponse<RequestGetDto>> Handle(GetRequestLogsQuery request, CancellationToken cancellationToken)
    {
        var clientRequest = await dbContext
            .Set<ClientRequest>()
            .AsNoTracking()
            .FirstOrDefaultAsync(entity => entity.Id == request.Id, cancellationToken);

        var logs = await dbContext
            .Set<AuditLog>()
            .AsNoTracking()
            .Where(entity => entity.EntityId == request.Id && entity.EntityType == nameof(ClientRequest))
            .OrderByDescending(entity => entity.Id)
            .ToListAsync(cancellationToken);

        var response = new AuditLogsResponse<RequestGetDto>
        {
            Auditable = mapper.Map<AuditableGetDto>(clientRequest),
            AuditLogs = mapper.Map<ICollection<AuditLogGetDto<RequestGetDto>>>(logs)
        };

        return response;
    }
}