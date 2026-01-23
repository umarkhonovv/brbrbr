using AutoMapper;
using Darian.Service.Application.Common.AuditLogs.Queries;
using Darian.Service.Application.DTOs.AuditLogs;
using Darian.Service.Application.DTOs.InventoryTransfers;
using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Entities.InventoryTransfers;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.AuditLogs.QueryHandlers;

public class GetInventoryTransferLogsQueryHandler(
    IMapper mapper,
    ApplicationDbContext dbContext
    ) : IQueryHandler<GetInventoryTransferLogsQuery, AuditLogsResponse<InventoryTransferGetDto>>
{
    public async Task<AuditLogsResponse<InventoryTransferGetDto>> Handle(GetInventoryTransferLogsQuery request, CancellationToken cancellationToken)
    {
        var bin = await dbContext
            .Set<InventoryTransfer>()
            .FirstOrDefaultAsync(entity => entity.Id == request.Id);

        var logs = await dbContext
            .Set<AuditLog>()
            .Where(entity => entity.EntityId == request.Id && entity.EntityType == nameof(InventoryTransfer))
            .OrderByDescending(entity => entity.Id)
            .ToListAsync(cancellationToken);

        var response = new AuditLogsResponse<InventoryTransferGetDto>
        {
            Auditable = mapper.Map<AuditableGetDto>(bin),
            AuditLogs = mapper.Map<ICollection<AuditLogGetDto<InventoryTransferGetDto>>>(logs)
        };

        return response;
    }
}