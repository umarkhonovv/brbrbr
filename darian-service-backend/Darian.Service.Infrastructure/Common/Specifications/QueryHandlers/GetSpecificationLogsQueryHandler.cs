using AutoMapper;
using Darian.Service.Application.Common.Specifications.Queries;
using Darian.Service.Application.DTOs.Auditables;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Entities.Specifications;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Specifications.QueryHandlers;

public class GetSpecificationLogsQueryHandler(IMapper mapper, ApplicationDbContext dbContext)
    : IQueryHandler<GetSpecificationLogsQuery, List<AuditLogDto>>
{
    public async Task<List<AuditLogDto>> Handle(GetSpecificationLogsQuery request, CancellationToken cancellationToken)
    {
        var logs = await dbContext.AuditLogs
            .Where(entity => entity.EntityId == request.Id && entity.EntityType == nameof(Specification))
            .Include(entity => entity.ModifiedBy)
            .ToListAsync(cancellationToken);

        return mapper.Map<List<AuditLogDto>>(logs);
    }
}