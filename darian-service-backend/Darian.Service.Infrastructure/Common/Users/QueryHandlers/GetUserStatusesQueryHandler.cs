using AutoMapper;
using Darian.Service.Application.Common.Users.Queries;
using Darian.Service.Application.DTOs;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Users.QueryHandlers;

public class GetUserStatusesQueryHandler(ApplicationDbContext applicationDbContext, IMapper mapper) : IQueryHandler<GetUserStatusQuery, List<CommonDto>>
{
    public async Task<List<CommonDto>> Handle(GetUserStatusQuery request, CancellationToken cancellationToken)
    {
        var query = applicationDbContext.UserStatuses.Where(x => true);
        var result =  await query.ToListAsync(cancellationToken);
        return mapper.Map<List<CommonDto>>(result);
    }
}