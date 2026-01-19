using AutoMapper;
using Darian.Service.Application.Common.AuditLogs.Queries;
using Darian.Service.Application.DTOs.AuditLogs;
using Darian.Service.Application.DTOs.Specifications;
using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Entities.Specifications;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.AuditLogs.QueryHandlers;

public class GetSpecificationLogsQueryHandler(
    IMapper mapper,
    ApplicationDbContext dbContext
    ) : IQueryHandler<GetSpecificationLogsQuery, AuditLogsResponse<SpecificationGetDto>>
{
    public async Task<AuditLogsResponse<SpecificationGetDto>> Handle(GetSpecificationLogsQuery request, CancellationToken cancellationToken)
    {
        var serviceEntity = await dbContext
            .Set<Specification>()
            .AsNoTracking()
            .FirstOrDefaultAsync(entity => entity.Id == request.Id, cancellationToken);

        var log = await dbContext
            .Set<AuditLog>()
            .AsNoTracking()
            .Where(entity => entity.EntityId == request.Id && entity.EntityType == nameof(Specification))
            .OrderByDescending(entity => entity.Id)
            .ToListAsync(cancellationToken);

        var response = new AuditLogsResponse<SpecificationGetDto>
        {
            Auditable = mapper.Map<AuditableGetDto>(serviceEntity),
            AuditLogs = mapper.Map<ICollection<AuditLogGetDto<SpecificationGetDto>>>(log)
        };

        return response;
    }
}