using AutoMapper;
using Darian.Service.Application.Common.AuditLogs.Queries;
using Darian.Service.Application.DTOs.AuditLogs;
using Darian.Service.Application.DTOs.Branches;
using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Entities.Commons;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.AuditLogs.QueryHandlers;

public class GetBranchLogsQueryHandler(
    IMapper mapper,
    ApplicationDbContext dbContext
    ) : IQueryHandler<GetBranchLogsQuery, AuditLogsResponse<BranchLines>>
{
    public async Task<AuditLogsResponse<BranchLines>> Handle(GetBranchLogsQuery request, CancellationToken cancellationToken)
    {
        var bin = await dbContext
            .Set<Branch>()
            .FirstOrDefaultAsync(entity => entity.Id == request.Id);

        var logs = await dbContext
            .Set<AuditLog>()
            .Where(entity => entity.EntityId == request.Id && entity.EntityType == nameof(Branch))
            .OrderByDescending(entity => entity.Id)
            .ToListAsync(cancellationToken);

        var response = new AuditLogsResponse<BranchLines>
        {
            Auditable = mapper.Map<AuditableGetDto>(bin),
            AuditLogs = mapper.Map<ICollection<AuditLogGetDto<BranchLines>>>(logs)
        };

        return response;
    }
}