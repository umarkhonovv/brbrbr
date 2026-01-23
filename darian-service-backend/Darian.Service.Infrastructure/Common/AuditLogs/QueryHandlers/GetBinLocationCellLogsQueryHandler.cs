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

public class GetBinLocationCellLogsQueryHandler(
    ApplicationDbContext dbContext,
    IMapper mapper
    ) : IQueryHandler<GetBinLocationCellLogsQuery, AuditLogsResponse<BinLocationCellsGetDto>>
{
    public async Task<AuditLogsResponse<BinLocationCellsGetDto>> Handle(GetBinLocationCellLogsQuery request, CancellationToken cancellationToken)
    {
        var bin = await dbContext
            .Set<BinLocationCell>()
            .Include(entity => entity.BinLocation)
            .FirstOrDefaultAsync(entity => entity.Id == request.Id);

        var logs = await dbContext
            .Set<AuditLog>()
            .Where(entity => entity.EntityId == request.Id && entity.EntityType == nameof(BinLocationCell))
            .OrderByDescending(entity => entity.Id)
            .ToListAsync(cancellationToken);

        var response = new AuditLogsResponse<BinLocationCellsGetDto>
        {
            Auditable = mapper.Map<AuditableGetDto>(bin),
            AuditLogs = mapper.Map<ICollection<AuditLogGetDto<BinLocationCellsGetDto>>>(logs)
        };

        return response;
    }
}