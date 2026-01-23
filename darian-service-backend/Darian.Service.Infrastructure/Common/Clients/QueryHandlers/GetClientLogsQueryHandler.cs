using AutoMapper;
using Darian.Service.Application.Common.Clients.Queries;
using Darian.Service.Application.DTOs.Auditables;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Entities.Clients;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Clients.QueryHandlers;

public class GetClientLogsQueryHandler(ApplicationDbContext dbContext, IMapper mapper) : IQueryHandler<GetClientLogsQuery, List<AuditLogDto>>
{
    public async Task<List<AuditLogDto>> Handle(GetClientLogsQuery request, CancellationToken cancellationToken)
    {
        var logs = await dbContext.AuditLogs
            .Where(entity => entity.EntityId == request.Id && entity.EntityType == nameof(Client))
            .Include(entity => entity.ModifiedBy)
            .ToListAsync(cancellationToken);

        return mapper.Map<List<AuditLogDto>>(logs);
    }
}