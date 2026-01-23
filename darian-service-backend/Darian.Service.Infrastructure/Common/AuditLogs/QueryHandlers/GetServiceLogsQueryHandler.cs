using AutoMapper;
using Darian.Service.Application.Common.AuditLogs.Queries;
using Darian.Service.Application.DTOs.AuditLogs;
using Darian.Service.Application.DTOs.Services;
using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Entities.Services;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.AuditLogs.QueryHandlers;

public class GetServiceLogsQueryHandler(
    IMapper mapper,
    ApplicationDbContext dbContext
    ) : IQueryHandler<GetServiceLogsQuery, AuditLogsResponse<ServiceGetLines>>
{
    public async Task<AuditLogsResponse<ServiceGetLines>> Handle(GetServiceLogsQuery request, CancellationToken cancellationToken)
    {
        var serviceEntity = await dbContext
            .Set<ServiceEntity>()
            .AsNoTracking()
            .FirstOrDefaultAsync(entity => entity.Id == request.Id, cancellationToken);

        var log = await dbContext
            .Set<AuditLog>()
            .AsNoTracking()
            .Where(entity => entity.EntityId == request.Id && entity.EntityType == nameof(ServiceEntity))
            .OrderByDescending(entity => entity.Id)
            .ToListAsync(cancellationToken);

        var response = new AuditLogsResponse<ServiceGetLines>
        {
            Auditable = mapper.Map<AuditableGetDto>(serviceEntity),
            AuditLogs = mapper.Map<ICollection<AuditLogGetDto<ServiceGetLines>>>(log)
        };

        return response;
    }
}