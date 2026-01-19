using AutoMapper;
using Darian.Service.Application.Common.AuditLogs.Queries;
using Darian.Service.Application.DTOs.AuditLogs;
using Darian.Service.Application.DTOs.Warehouses;
using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Entities.Warehouses;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.AuditLogs.QueryHandlers;

public class GetBinLocationLogsQueryHandler(
    ApplicationDbContext dbContext,
    IMapper mapper
    ) : IQueryHandler<GetBinLocationLogsQuery, AuditLogsResponse<BinLocationGetDto>>
{
    public async Task<AuditLogsResponse<BinLocationGetDto>> Handle(GetBinLocationLogsQuery request, CancellationToken cancellationToken)
    {
        var bin = await dbContext
            .Set<BinLocation>()
            .Include(entity => entity.Warehouse)
            .FirstOrDefaultAsync(entity => entity.Id == request.Id);

        var logs = await dbContext
            .Set<AuditLog>()
            .Where(entity => entity.EntityId == request.Id && entity.EntityType == nameof(BinLocation))
            .OrderByDescending(entity => entity.Id)
            .ToListAsync(cancellationToken);

        var response = new AuditLogsResponse<BinLocationGetDto>
        {
            Auditable = mapper.Map<AuditableGetDto>(bin),
            AuditLogs = mapper.Map<ICollection<AuditLogGetDto<BinLocationGetDto>>>(logs)
        };

        return response;
    }
}