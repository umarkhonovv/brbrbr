using AutoMapper;
using Darian.Service.Application.Common.AuditLogs.Queries;
using Darian.Service.Application.DTOs.AuditLogs;
using Darian.Service.Application.DTOs.Item;
using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.AuditLogs.QueryHandlers;

public class GetItemWarehouseLogsQueryHandler(
    ApplicationDbContext dbContext,
    IMapper mapper
    ) : IQueryHandler<GetItemWarehouseLogsQuery, AuditLogsResponse<ItemWarehouseGetDto>>
{
    public async Task<AuditLogsResponse<ItemWarehouseGetDto>> Handle(GetItemWarehouseLogsQuery request, CancellationToken cancellationToken)
    {
        var item = await dbContext
            .Set<ItemWarehouse>()
            .FirstOrDefaultAsync(entity => entity.Id == request.Id);

        var logs = await dbContext
            .Set<AuditLog>()
            .Where(entity => entity.EntityId == request.Id && entity.EntityType == nameof(ItemWarehouse))
            .OrderByDescending(entity => entity.Id)
            .ToListAsync(cancellationToken);

        var response = new AuditLogsResponse<ItemWarehouseGetDto>
        {
            Auditable = mapper.Map<AuditableGetDto>(item),
            AuditLogs = mapper.Map<ICollection<AuditLogGetDto<ItemWarehouseGetDto>>>(logs)
        };

        return response;
    }
}