using AutoMapper;
using Darian.Service.Application.Common.AuditLogs.Queries;
using Darian.Service.Application.DTOs.AuditLogs;
using Darian.Service.Application.DTOs.Users;
using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Entities.Users;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.AuditLogs.QueryHandlers;

public class GetUserLogsQueryHandler(
    IMapper mapper,
    ApplicationDbContext dbContext
    ) : IQueryHandler<GetUserLogsQuery, AuditLogsResponse<UserGetDto>>
{
    public async Task<AuditLogsResponse<UserGetDto>> Handle(GetUserLogsQuery request, CancellationToken cancellationToken)
    {
        var serviceEntity = await dbContext
            .Set<User>()
            .AsNoTracking()
            .Include(entity => entity.CreatedBy)
            .Include(entity => entity.ModifiedBy)
            .Include(entity => entity.CanceledBy)
            .FirstOrDefaultAsync(entity => entity.Id == request.Id, cancellationToken);

        var log = await dbContext
            .Set<AuditLog>()
            .AsNoTracking()
            .Where(entity => entity.EntityId == request.Id && entity.EntityType == nameof(User))
            .OrderByDescending(entity => entity.Id)
            .ToListAsync(cancellationToken);

        var response = new AuditLogsResponse<UserGetDto>
        {
            Auditable = mapper.Map<AuditableGetDto>(serviceEntity),
            AuditLogs = mapper.Map<ICollection<AuditLogGetDto<UserGetDto>>>(log)
        };

        return response;
    }
}