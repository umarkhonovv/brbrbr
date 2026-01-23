using AutoMapper;
using Darian.Service.Application.Common.Commons.Branches.Queries;
using Darian.Service.Application.DTOs.Auditables;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Entities.Commons;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Commons.Branches.QueryHandlers;

public class GetBranchLogsQueryHandler(ApplicationDbContext dbContext, IMapper mapper) : IQueryHandler<GetBranchLogsQuery, List<AuditLogDto>>
{
    public async Task<List<AuditLogDto>> Handle(GetBranchLogsQuery request, CancellationToken cancellationToken)
    {
        var query = await dbContext.AuditLogs
            .Where(entity => entity.EntityId == request.Id && entity.EntityType == nameof(Branch))
            .Include(entity => entity.ModifiedBy)
            .ToListAsync(cancellationToken);

        return mapper.Map<List<AuditLogDto>>(query);
    }
}