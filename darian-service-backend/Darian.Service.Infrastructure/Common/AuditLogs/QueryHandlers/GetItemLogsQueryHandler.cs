using AutoMapper;
using Darian.Service.Application.Common.AuditLogs.Queries;
using Darian.Service.Application.DTOs.AuditLogs;
using Darian.Service.Application.DTOs.Branches;
using Darian.Service.Application.DTOs.Item;
using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Entities.Commons;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.AuditLogs.QueryHandlers;

public class GetItemLogsQueryHandler(
    IMapper mapper,
    ApplicationDbContext dbContext
    ) : IQueryHandler<GetItemLogsQuery, AuditLogsResponse<ItemsGetDto>>
{
    public async Task<AuditLogsResponse<ItemsGetDto>> Handle(GetItemLogsQuery request, CancellationToken cancellationToken)
    {
        var item = await dbContext
            .Set<Item>()
            .FirstOrDefaultAsync(entity => entity.Id == request.Id);

        var logs = await dbContext
            .Set<AuditLog>()
            .Where(entity => entity.EntityId == request.Id && entity.EntityType == nameof(Item))
            .OrderByDescending(entity => entity.Id)
            .ToListAsync(cancellationToken);

        var response = new AuditLogsResponse<ItemsGetDto>
        {
            Auditable = mapper.Map<AuditableGetDto>(item),
            AuditLogs = mapper.Map<ICollection<AuditLogGetDto<ItemsGetDto>>>(logs)
        };

        return response;
    }
}