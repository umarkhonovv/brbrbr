using AutoMapper;
using Darian.Service.Application.Common.AuditLogs.Queries;
using Darian.Service.Application.DTOs.AuditLogs;
using Darian.Service.Application.DTOs.Clients;
using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Entities.Clients;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.AuditLogs.QueryHandlers;

public class GetClientLogsQueryHandler(
    IMapper mapper,
    ApplicationDbContext dbContext
    ) : IQueryHandler<GetClientLogsQuery, AuditLogsResponse<ClientGetLines>>
{
    public async Task<AuditLogsResponse<ClientGetLines>> Handle(GetClientLogsQuery request, CancellationToken cancellationToken)
    {
        var client = await dbContext
            .Set<Client>()
            .FirstOrDefaultAsync(entity => entity.Id == request.Id, cancellationToken);

        var logs = await dbContext
            .Set<AuditLog>()
            .Where(entity => entity.EntityId == request.Id && entity.EntityType == nameof(Client))
            .OrderByDescending(entity => entity.Id)
            .ToListAsync(cancellationToken);

        var response = new AuditLogsResponse<ClientGetLines>
        {
            Auditable = mapper.Map<AuditableGetDto>(client),
            AuditLogs = mapper.Map<ICollection<AuditLogGetDto<ClientGetLines>>>(logs)
        };

        return response;
    }
}